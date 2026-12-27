using UnityEngine;
using UnityEngine.SceneManagement;

namespace RangBarse.Core
{
    /// <summary>
    /// Bootstraps from the Home entry scene straight into the sunlit Courtyard scene,
    /// where the live courtyard and UI overlays live.
    /// </summary>
    public class HomeSceneLoader : MonoBehaviour
    {
        [SerializeField] private string courtyardSceneName = "Courtyard";

        private void Start()
        {
            if (string.IsNullOrEmpty(courtyardSceneName))
            {
                return;
            }

            if (Application.CanStreamedLevelBeLoaded(courtyardSceneName))
            {
                SceneManager.LoadScene(courtyardSceneName);
            }
            else
            {
                Debug.LogError($"[HomeSceneLoader] Scene '{courtyardSceneName}' is not in Build Settings.", this);
            }
        }
    }
}
