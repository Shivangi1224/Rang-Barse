using System;
using System.Collections.Generic;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Holds a participant's secret target slip, assigned weapon rule, and Double Agent flag.
    /// </summary>
    [Serializable]
    public struct AssignmentRecord
    {
        public string ParticipantId;
        public string TargetId;
        public WeaponRuleType WeaponRule;
        public bool IsDoubleAgent;

        public bool HasTarget => !string.IsNullOrEmpty(TargetId);
    }

    /// <summary>
    /// Manages the Secret Colour War target ring: guarantees no self-targets, handles target
    /// and weapon inheritance when a target is tagged out, supports Double Agents, and runs
    /// mid-match Weapon Swap events with the nearest active participant.
    /// </summary>
    public class TargetAssignmentSystem : MonoBehaviour
    {
        private readonly Dictionary<string, AssignmentRecord> assignments = new Dictionary<string, AssignmentRecord>();
        private readonly List<string> ringOrder = new List<string>(8);
        private readonly List<WeaponRuleType> fallbackDeck = new List<WeaponRuleType>
        {
            WeaponRuleType.DryGulalCheek,
            WeaponRuleType.WaterSprayBack,
            WeaponRuleType.WaterBalloonSplash,
            WeaponRuleType.TheWhisperStealth,
            WeaponRuleType.TheSniperRange,
            WeaponRuleType.TheSplashZoneChaos
        };

        /// <summary>Raised whenever any participant's target or weapon assignment changes.</summary>
        public event Action<AssignmentRecord> OnAssignmentChanged;

        /// <summary>Raised when a Weapon Swap event exchanges weapon cards across participants.</summary>
        public event Action OnWeaponsSwapped;

        public int AssignmentCount => assignments.Count;

        /// <summary>
        /// Deals a closed ring of secret targets (never self-targeted) and weapon rules
        /// to <paramref name="participantIds"/>. Optionally designates Double Agents who
        /// receive no initial target.
        /// </summary>
        public void AssignRing(
            IReadOnlyList<string> participantIds,
            IReadOnlyList<WeaponRuleType> availableRules = null,
            int doubleAgentCount = 0,
            int seed = 0)
        {
            assignments.Clear();
            ringOrder.Clear();

            if (participantIds == null || participantIds.Count < 2)
            {
                return;
            }

            System.Random rng = seed != 0 ? new System.Random(seed) : new System.Random();

            for (int i = 0; i < participantIds.Count; i++)
            {
                if (!string.IsNullOrEmpty(participantIds[i]))
                {
                    ringOrder.Add(participantIds[i]);
                }
            }

            Shuffle(ringOrder, rng);

            IReadOnlyList<WeaponRuleType> deck =
                availableRules != null && availableRules.Count > 0 ? availableRules : fallbackDeck;

            HashSet<string> doubleAgents = new HashSet<string>();
            int clampedAgents = Mathf.Clamp(doubleAgentCount, 0, Mathf.Max(0, ringOrder.Count - 2));
            for (int i = 0; i < clampedAgents; i++)
            {
                doubleAgents.Add(ringOrder[rng.Next(ringOrder.Count)]);
            }

            // Build the ring using only non-Double-Agent hunters so the loop stays closed.
            List<string> hunterOrder = new List<string>(ringOrder.Count);
            for (int i = 0; i < ringOrder.Count; i++)
            {
                if (!doubleAgents.Contains(ringOrder[i]))
                {
                    hunterOrder.Add(ringOrder[i]);
                }
            }

            for (int i = 0; i < ringOrder.Count; i++)
            {
                string id = ringOrder[i];
                bool isAgent = doubleAgents.Contains(id);
                WeaponRuleType rule = deck[rng.Next(deck.Count)];
                string target = string.Empty;

                if (!isAgent && hunterOrder.Count >= 2)
                {
                    int idx = hunterOrder.IndexOf(id);
                    target = hunterOrder[(idx + 1) % hunterOrder.Count];
                }

                AssignmentRecord record = new AssignmentRecord
                {
                    ParticipantId = id,
                    TargetId = target,
                    WeaponRule = rule,
                    IsDoubleAgent = isAgent
                };
                assignments[id] = record;
                OnAssignmentChanged?.Invoke(record);
            }
        }

        /// <summary>Retrieves the current assignment for a participant.</summary>
        public bool TryGetAssignment(string participantId, out AssignmentRecord record)
        {
            if (string.IsNullOrEmpty(participantId))
            {
                record = default;
                return false;
            }

            return assignments.TryGetValue(participantId, out record);
        }

        /// <summary>Returns the current hunter assigned to tag <paramref name="targetId"/>, or empty string.</summary>
        public string FindHunterOf(string targetId)
        {
            if (string.IsNullOrEmpty(targetId))
            {
                return string.Empty;
            }

            foreach (KeyValuePair<string, AssignmentRecord> kvp in assignments)
            {
                if (kvp.Value.TargetId == targetId)
                {
                    return kvp.Key;
                }
            }

            return string.Empty;
        }

        /// <summary>Returns whether <paramref name="attackerId"/> is assigned to tag <paramref name="targetId"/>.</summary>
        public bool IsValidTarget(string attackerId, string targetId)
        {
            if (string.IsNullOrEmpty(attackerId) || string.IsNullOrEmpty(targetId) || attackerId == targetId)
            {
                return false;
            }

            return assignments.TryGetValue(attackerId, out AssignmentRecord rec) && rec.TargetId == targetId;
        }

        /// <summary>
        /// Processes a confirmed tag: the attacker inherits the tagged-out target's next target
        /// and weapon rule, and any other hunter targeting the tagged-out participant is redirected.
        /// </summary>
        public bool HandleTargetTaggedOut(string attackerId, string taggedOutId)
        {
            if (!assignments.TryGetValue(taggedOutId, out AssignmentRecord outRecord))
            {
                return false;
            }

            string inheritedTarget = outRecord.TargetId;
            WeaponRuleType inheritedRule = outRecord.WeaponRule;
            assignments.Remove(taggedOutId);

            if (assignments.TryGetValue(attackerId, out AssignmentRecord attackerRec))
            {
                if (attackerRec.TargetId == taggedOutId)
                {
                    attackerRec.TargetId = inheritedTarget == attackerId ? string.Empty : inheritedTarget;
                    attackerRec.WeaponRule = inheritedRule;
                    assignments[attackerId] = attackerRec;
                    OnAssignmentChanged?.Invoke(attackerRec);
                }
            }

            // Redirect any other hunter whose target was just tagged out (e.g., via bounty).
            List<string> redirectIds = null;
            foreach (KeyValuePair<string, AssignmentRecord> kvp in assignments)
            {
                if (kvp.Key != attackerId && kvp.Value.TargetId == taggedOutId)
                {
                    if (redirectIds == null) redirectIds = new List<string>(2);
                    redirectIds.Add(kvp.Key);
                }
            }

            if (redirectIds != null)
            {
                for (int i = 0; i < redirectIds.Count; i++)
                {
                    string hId = redirectIds[i];
                    AssignmentRecord hRec = assignments[hId];
                    hRec.TargetId = inheritedTarget == hId ? string.Empty : inheritedTarget;
                    assignments[hId] = hRec;
                    OnAssignmentChanged?.Invoke(hRec);
                }
            }

            return true;
        }

        /// <summary>
        /// Swaps weapon rules between each active participant and their closest active neighbour.
        /// </summary>
        public void SwapWeaponsWithClosest(IReadOnlyDictionary<string, Vector3> activePositions)
        {
            if (activePositions == null || activePositions.Count < 2)
            {
                return;
            }

            List<string> ids = new List<string>(activePositions.Count);
            foreach (string id in activePositions.Keys)
            {
                if (assignments.ContainsKey(id))
                {
                    ids.Add(id);
                }
            }

            HashSet<string> swapped = new HashSet<string>();
            for (int i = 0; i < ids.Count; i++)
            {
                string idA = ids[i];
                if (swapped.Contains(idA))
                {
                    continue;
                }

                string closestId = string.Empty;
                float bestDistSq = float.MaxValue;
                Vector3 posA = activePositions[idA];

                for (int j = 0; j < ids.Count; j++)
                {
                    string idB = ids[j];
                    if (idB == idA || swapped.Contains(idB))
                    {
                        continue;
                    }

                    float distSq = (activePositions[idB] - posA).sqrMagnitude;
                    if (distSq < bestDistSq)
                    {
                        bestDistSq = distSq;
                        closestId = idB;
                    }
                }

                if (!string.IsNullOrEmpty(closestId))
                {
                    AssignmentRecord recA = assignments[idA];
                    AssignmentRecord recB = assignments[closestId];

                    WeaponRuleType temp = recA.WeaponRule;
                    recA.WeaponRule = recB.WeaponRule;
                    recB.WeaponRule = temp;

                    assignments[idA] = recA;
                    assignments[closestId] = recB;
                    swapped.Add(idA);
                    swapped.Add(closestId);

                    OnAssignmentChanged?.Invoke(recA);
                    OnAssignmentChanged?.Invoke(recB);
                }
            }

            if (swapped.Count > 0)
            {
                OnWeaponsSwapped?.Invoke();
            }
        }

        /// <summary>Clears all active target slips (used for The Purge free-for-all or match reset).</summary>
        public void ClearAllAssignments()
        {
            assignments.Clear();
            ringOrder.Clear();
        }

        private static void Shuffle(List<string> list, System.Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Next(i + 1);
                string tmp = list[i];
                list[i] = list[j];
                list[j] = tmp;
            }
        }
    }
}
