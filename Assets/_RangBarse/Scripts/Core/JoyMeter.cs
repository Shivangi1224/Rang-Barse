using System;

namespace RangBarse.Core
{
    /// <summary>
    /// Shared match Joy meter (0–100) that rises by half of every personal Joy award.
    /// Uses float storage so half of odd awards (e.g. +5 -> +2.5) is preserved accurately.
    /// </summary>
    public sealed class JoyMeter
    {
        public const float MaxValue = 100f;

        /// <summary>Raised whenever the shared Joy value changes.</summary>
        public event Action<float> OnValueChanged;

        public float Value { get; private set; }
        public bool IsFull => Value >= MaxValue - 1e-4f;

        /// <summary>
        /// Adds half of a personal Joy award to the shared meter, clamped to 0..100.
        /// </summary>
        public void AddPersonalJoy(int personalJoyAward)
        {
            if (personalJoyAward <= 0)
            {
                return;
            }

            float next = Value + personalJoyAward * 0.5f;
            if (next > MaxValue)
            {
                next = MaxValue;
            }

            if (Math.Abs(next - Value) > 1e-5f)
            {
                Value = next;
                OnValueChanged?.Invoke(Value);
            }
        }

        /// <summary>Resets the shared Joy meter back to 0.</summary>
        public void Reset()
        {
            Value = 0f;
            OnValueChanged?.Invoke(Value);
        }
    }
}
