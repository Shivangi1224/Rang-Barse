using System;
using RangBarse.AI;
using RangBarse.Color;
using RangBarse.Core;
using RangBarse.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace RangBarse.UI
{
    /// <summary>
    /// Runs the 4-second Photo finale sequence (<c>UIDesign.md §5.6</c>):
    /// selects highest Style (tie: most painted zones), locks input, poses everyone,
    /// dollies a dedicated finale camera, renders to a <see cref="RenderTexture"/> without HUD,
    /// draws the gold frame + 1 s white-kurta ghost, fires shutter sound hook, and skips after 1.5 s.
    /// </summary>
    public class PhotoFinaleController : MonoBehaviour
    {
        public const float SkipAllowedAfterSeconds = 1.5f;
        public const float TotalSequenceSeconds = 4.0f;
        private const float GhostStartSeconds = 1.0f;
        private const float GhostDurationSeconds = 1.0f;

        [SerializeField] private UITheme theme;
        [SerializeField] private GameManager gameManager;
        [SerializeField] private ScoreDebugHud scoreSource;
        [SerializeField] private Canvas matchHudCanvas;
        [SerializeField] private CanvasGroup photoOverlayGroup;
        [SerializeField] private CanvasGroup whiteGhostGroup;
        [SerializeField] private Text holdStillText;
        [SerializeField] private Camera photoCamera;
        [SerializeField] private AudioSource shutterAudioSource;
        [SerializeField] private AudioClip shutterClip;
        [SerializeField] private ColorBody[] contestants;
        [SerializeField] private ThirdPersonMotor playerMotor;
        [SerializeField] private BotBrain[] bots;
        [SerializeField] private ResultsScreenView resultsView;

        private RenderTexture capturedPhoto;
        private ColorBody winnerBody;
        private float sequenceElapsed;
        private bool isRunning;
        private bool photoCaptured;
        private bool shutterFired;
        private Vector3 dollyStartPos;
        private Vector3 dollyEndPos;
        private Vector3 lookTarget;

        /// <summary>Raised when the photo shutter fires (audio/VFX hook).</summary>
        public event Action OnShutterFired;

        public RenderTexture CapturedPhoto => capturedPhoto;
        public ColorBody WinnerBody => winnerBody;
        public bool IsRunning => isRunning;
        public bool HasCapturedPhoto => photoCaptured && capturedPhoto != null;

        private void Awake()
        {
            EnsureRenderTexture();
            if (gameManager != null)
            {
                gameManager.OnStateChanged += HandleGameStateChanged;
            }
            SetOverlayVisible(false);
        }

        private void OnDestroy()
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleGameStateChanged;
            }

            if (capturedPhoto != null)
            {
                capturedPhoto.Release();
                Destroy(capturedPhoto);
            }
        }

        /// <summary>
        /// Selects the photo subject: highest Style, tie-breaking by most painted zones.
        /// </summary>
        public static ColorBody SelectWinner(ColorBody[] candidates, Scoreboard scoreboard)
        {
            if (candidates == null || candidates.Length == 0)
            {
                return null;
            }

            ColorBody best = null;
            int bestStyle = int.MinValue;
            int bestPainted = -1;

            for (int i = 0; i < candidates.Length; i++)
            {
                ColorBody body = candidates[i];
                if (body == null)
                {
                    continue;
                }

                int style = 0;
                if (scoreboard != null && scoreboard.Scores.TryGetValue(body.CharacterId, out CharacterScore s))
                {
                    style = s.Style;
                }

                int painted = CountPaintedZones(body);
                if (best == null || style > bestStyle || (style == bestStyle && painted > bestPainted))
                {
                    best = body;
                    bestStyle = style;
                    bestPainted = painted;
                }
            }

            return best;
        }

        /// <summary>Counts how many of a character's 6 zones are currently painted.</summary>
        public static int CountPaintedZones(ColorBody body)
        {
            if (body == null)
            {
                return 0;
            }

            int count = 0;
            for (int z = 0; z < 6; z++)
            {
                if (body.GetZoneColor((BodyZone)z) != RangColor.None)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>Wires scene references in code.</summary>
        public void Configure(
            UITheme uiTheme,
            GameManager gm,
            ScoreDebugHud score,
            Canvas hudCanvas,
            CanvasGroup overlay,
            CanvasGroup ghost,
            Text holdText,
            Camera finaleCam,
            ColorBody[] allContestants,
            ThirdPersonMotor motor,
            BotBrain[] allBots,
            ResultsScreenView results)
        {
            if (gameManager != null)
            {
                gameManager.OnStateChanged -= HandleGameStateChanged;
            }

            theme = uiTheme;
            gameManager = gm;
            scoreSource = score;
            matchHudCanvas = hudCanvas;
            photoOverlayGroup = overlay;
            whiteGhostGroup = ghost;
            holdStillText = holdText;
            photoCamera = finaleCam;
            contestants = allContestants;
            playerMotor = motor;
            bots = allBots;
            resultsView = results;

            if (gameManager != null && isActiveAndEnabled)
            {
                gameManager.OnStateChanged += HandleGameStateChanged;
            }
        }

        /// <summary>Skips immediately to Results if at least 1.5 s have elapsed.</summary>
        public bool TrySkipToResults()
        {
            if (!isRunning || sequenceElapsed < SkipAllowedAfterSeconds)
            {
                return false;
            }

            FinishToResults();
            return true;
        }

        private void HandleGameStateChanged(GameState state)
        {
            if (state == GameState.Photo)
            {
                BeginPhotoSequence();
            }
            else if (state == GameState.Dust || state == GameState.Menu)
            {
                isRunning = false;
                photoCaptured = false;
                SetOverlayVisible(false);
                SetControlsLocked(false);
                if (matchHudCanvas != null)
                {
                    matchHudCanvas.enabled = (state != GameState.Menu);
                }
                if (photoCamera != null)
                {
                    photoCamera.enabled = false;
                }
            }
        }

        private void BeginPhotoSequence()
        {
            EnsureRenderTexture();
            isRunning = true;
            photoCaptured = false;
            shutterFired = false;
            sequenceElapsed = 0f;

            winnerBody = SelectWinner(contestants, scoreSource != null ? scoreSource.Scoreboard : null);
            SetControlsLocked(true);

            // Pose everyone toward the winner or courtyard camera.
            if (winnerBody != null)
            {
                lookTarget = winnerBody.transform.position + Vector3.up * 1.15f;
                Vector3 fwd = winnerBody.transform.forward;
                if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
                dollyStartPos = lookTarget + fwd * 4.8f + Vector3.up * 0.45f;
                dollyEndPos = lookTarget + fwd * 2.9f + Vector3.up * 0.15f;

                if (contestants != null)
                {
                    for (int i = 0; i < contestants.Length; i++)
                    {
                        ColorBody c = contestants[i];
                        if (c == null || c == winnerBody) continue;
                        Vector3 toCam = dollyEndPos - c.transform.position;
                        toCam.y = 0f;
                        if (toCam.sqrMagnitude > 0.01f)
                        {
                            c.transform.rotation = Quaternion.LookRotation(toCam.normalized);
                        }
                    }
                }
            }

            if (photoCamera != null)
            {
                photoCamera.transform.position = dollyStartPos;
                photoCamera.transform.LookAt(lookTarget);
                photoCamera.enabled = true;
            }

            if (matchHudCanvas != null)
            {
                matchHudCanvas.enabled = false;
            }

            if (holdStillText != null)
            {
                holdStillText.text = "Hold still.";
                if (theme != null) holdStillText.color = theme.Cloth;
            }

            SetOverlayVisible(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void Update()
        {
            if (!isRunning)
            {
                return;
            }

            sequenceElapsed += Time.unscaledDeltaTime;

            // Dolly finale camera gently toward winner.
            if (photoCamera != null)
            {
                float t = Mathf.Clamp01(sequenceElapsed / 2.2f);
                float eased = 1f - (1f - t) * (1f - t);
                photoCamera.transform.position = Vector3.Lerp(dollyStartPos, dollyEndPos, eased);
                photoCamera.transform.LookAt(lookTarget);
            }

            // 1 s white-kurta ghost fades in to 30% then back out.
            if (whiteGhostGroup != null)
            {
                float ghostAge = sequenceElapsed - GhostStartSeconds;
                if (ghostAge >= 0f && ghostAge <= GhostDurationSeconds)
                {
                    float u = ghostAge / GhostDurationSeconds;
                    whiteGhostGroup.alpha = Mathf.Sin(u * Mathf.PI) * 0.30f;
                }
                else
                {
                    whiteGhostGroup.alpha = 0f;
                }
            }

            // Capture clean RenderTexture without HUD once camera settles (~1.1 s).
            if (!photoCaptured && sequenceElapsed >= 1.1f)
            {
                photoCaptured = true;
                StartCoroutine(CaptureOneFrameCoroutine(null));
            }

            if (!shutterFired && sequenceElapsed >= 2.2f)
            {
                shutterFired = true;
                if (shutterAudioSource != null && shutterClip != null)
                {
                    shutterAudioSource.PlayOneShot(shutterClip);
                }
                OnShutterFired?.Invoke();
            }

            // Allow skip after 1.5 s with Space / Enter / left click.
            if (sequenceElapsed >= SkipAllowedAfterSeconds && IsSkipPressed())
            {
                TrySkipToResults();
                return;
            }

            if (sequenceElapsed >= TotalSequenceSeconds)
            {
                FinishToResults();
            }
        }

        /// <summary>
        /// Captures a real URP snapshot from the courtyard camera into <see cref="CapturedPhoto"/>
        /// for modes that jump directly to Results (Secret Colour War, Colour Challenges).
        /// </summary>
        public void CaptureSnapshotForResults(Action onReady)
        {
            EnsureRenderTexture();
            winnerBody = SelectWinner(contestants, scoreSource != null ? scoreSource.Scoreboard : null);
            if (winnerBody == null && playerMotor != null)
            {
                winnerBody = playerMotor.GetComponent<ColorBody>();
            }

            if (photoCamera != null && winnerBody != null)
            {
                lookTarget = winnerBody.transform.position + Vector3.up * 1.15f;
                Vector3 fwd = winnerBody.transform.forward;
                if (fwd.sqrMagnitude < 0.01f) fwd = Vector3.forward;
                float dist = 3.1f;
                if (Physics.Raycast(lookTarget, fwd, out RaycastHit wallHit, dist, ~0, QueryTriggerInteraction.Ignore))
                {
                    dist = Mathf.Max(1.2f, wallHit.distance - 0.35f);
                }
                photoCamera.transform.position = lookTarget + fwd * dist + Vector3.up * 0.25f;
                photoCamera.transform.LookAt(lookTarget);
            }

            photoCaptured = true;
            StartCoroutine(CaptureOneFrameCoroutine(onReady));
        }

        private System.Collections.IEnumerator CaptureOneFrameCoroutine(Action onComplete)
        {
            Camera cam = photoCamera != null ? photoCamera : Camera.main;
            if (cam == null || capturedPhoto == null)
            {
                onComplete?.Invoke();
                yield break;
            }

            RenderTexture prevTarget = cam.targetTexture;
            bool prevEnabled = cam.enabled;

            cam.targetTexture = capturedPhoto;
            cam.enabled = true;

            yield return new WaitForEndOfFrame();
            yield return new WaitForEndOfFrame();

            cam.targetTexture = prevTarget;
            if (cam == photoCamera && !isRunning)
            {
                cam.enabled = false;
            }
            else
            {
                cam.enabled = prevEnabled;
            }

            onComplete?.Invoke();
        }

        private void CapturePhotograph()
        {
            photoCaptured = true;
            if (photoCamera == null || capturedPhoto == null)
            {
                return;
            }

            photoCamera.targetTexture = capturedPhoto;
            photoCamera.enabled = true;
        }

        private void FinishToResults()
        {
            isRunning = false;
            SetOverlayVisible(false);

            if (photoCamera != null)
            {
                photoCamera.targetTexture = null;
                photoCamera.enabled = false;
            }

            if (resultsView != null)
            {
                bool localIsWinner = winnerBody != null && winnerBody.CharacterId == "You";
                resultsView.ShowResults(
                    capturedPhoto,
                    scoreSource != null ? scoreSource.Scoreboard : null,
                    localIsWinner);
            }

            if (gameManager != null && gameManager.CurrentState != GameState.Results)
            {
                gameManager.SetState(GameState.Results);
            }
        }

        private void SetControlsLocked(bool locked)
        {
            if (playerMotor != null) playerMotor.enabled = !locked;
            if (bots != null)
            {
                for (int i = 0; i < bots.Length; i++)
                {
                    if (bots[i] != null) bots[i].enabled = !locked;
                }
            }
        }

        private void SetOverlayVisible(bool visible)
        {
            if (photoOverlayGroup != null)
            {
                photoOverlayGroup.alpha = visible ? 1f : 0f;
                photoOverlayGroup.blocksRaycasts = visible;
            }
            if (!visible && whiteGhostGroup != null)
            {
                whiteGhostGroup.alpha = 0f;
            }
        }

        private void EnsureRenderTexture()
        {
            if (capturedPhoto == null)
            {
                capturedPhoto = new RenderTexture(960, 540, 24, RenderTextureFormat.Default);
                capturedPhoto.name = "RT_PhotoFinale";
                capturedPhoto.Create();
            }
        }

        private static bool IsSkipPressed()
        {
            Keyboard kb = Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame))
            {
                return true;
            }
            Mouse mouse = Mouse.current;
            if (mouse != null && mouse.leftButton.wasPressedThisFrame)
            {
                return true;
            }
            return false;
        }
    }
}
