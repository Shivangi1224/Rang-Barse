using System;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Exposes the current <see cref="MatchPhase"/> to AI and match systems.
    /// </summary>
    public class MatchPhaseProvider : MonoBehaviour
    {
        [SerializeField] private MatchPhase currentPhase = MatchPhase.Water;

        /// <summary>Raised whenever the active match phase changes.</summary>
        public event Action<MatchPhase> OnPhaseChanged;

        public MatchPhase CurrentPhase => currentPhase;

        /// <summary>Sets the current match phase and notifies listeners if changed.</summary>
        public void SetPhase(MatchPhase phase)
        {
            if (currentPhase == phase)
            {
                return;
            }

            currentPhase = phase;
            OnPhaseChanged?.Invoke(currentPhase);
        }
    }
}
