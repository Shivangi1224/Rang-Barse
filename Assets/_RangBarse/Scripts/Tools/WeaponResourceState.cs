using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Pure C# runtime state tracker for a water weapon's resources, cooldown,
    /// pressure, battery, pump readiness, charge progress, batch count, and high-output mode.
    /// Designed for zero allocations and straightforward EditMode unit testing.
    /// </summary>
    public sealed class WeaponResourceState
    {
        public float Water { get; private set; }
        public float MaxWater { get; private set; }
        public float Pressure { get; private set; }
        public float MaxPressure { get; private set; }
        public float Battery { get; private set; }
        public float MaxBattery { get; private set; }
        public int BatchCount { get; private set; }
        public int MaxBatchCount { get; private set; }
        public float CooldownRemaining { get; private set; }
        public float ChargeNormalized { get; private set; }
        public float HighOutputRemaining { get; private set; }
        public bool IsPumped { get; private set; }
        public bool IsCharging { get; private set; }

        public bool IsHighOutputActive => HighOutputRemaining > 0f;
        public float WaterNormalized => MaxWater > 0.001f ? Mathf.Clamp01(Water / MaxWater) : 1f;
        public float PressureNormalized => MaxPressure > 0.001f ? Mathf.Clamp01(Pressure / MaxPressure) : 1f;
        public float BatteryNormalized => MaxBattery > 0.001f ? Mathf.Clamp01(Battery / MaxBattery) : 1f;

        /// <summary>Initializes resource capacities from a <see cref="WeaponDefinition"/>.</summary>
        public void Initialize(WeaponDefinition def)
        {
            if (def == null)
            {
                MaxWater = 0f;
                MaxPressure = 0f;
                MaxBattery = 0f;
                MaxBatchCount = 0;
                ResetToFull();
                return;
            }

            MaxWater = Mathf.Max(0f, def.MaxWaterCapacity);
            MaxPressure = Mathf.Max(0f, def.MaxPressure);
            MaxBattery = Mathf.Max(0f, def.MaxBattery);
            MaxBatchCount = Mathf.Max(0, def.MaxBatchCount);
            ResetToFull();
        }

        /// <summary>Restores water, pressure, battery, batch count, and clears cooldowns/charges (rematch reset).</summary>
        public void ResetToFull()
        {
            Water = MaxWater;
            Pressure = MaxPressure;
            Battery = MaxBattery;
            BatchCount = MaxBatchCount;
            CooldownRemaining = 0f;
            ChargeNormalized = 0f;
            HighOutputRemaining = 0f;
            IsPumped = true;
            IsCharging = false;
        }

        /// <summary>Advances cooldown and high-output mode timers.</summary>
        public void Tick(float dt)
        {
            if (dt <= 0f)
            {
                return;
            }

            if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - dt);
            }

            if (HighOutputRemaining > 0f)
            {
                HighOutputRemaining = Mathf.Max(0f, HighOutputRemaining - dt);
            }
        }

        /// <summary>Returns whether the weapon satisfies cooldown and resource gates to fire.</summary>
        public bool CanFire(WeaponDefinition def, float waterCostOverride = -1f)
        {
            if (def == null || CooldownRemaining > 0.0001f)
            {
                return false;
            }

            if (def.RequiresPumpBeforeShot && !IsPumped)
            {
                return false;
            }

            float waterNeeded = waterCostOverride >= 0f ? waterCostOverride : def.WaterCostPerAction;
            if (MaxWater > 0f && Water + 0.0001f < waterNeeded)
            {
                return false;
            }

            if (MaxPressure > 0f && Pressure <= 0.05f)
            {
                return false;
            }

            if (MaxBattery > 0f && Battery + 0.0001f < def.BatteryCostPerShot)
            {
                return false;
            }

            if (MaxBatchCount > 0 && BatchCount <= 0)
            {
                return false;
            }

            return true;
        }

        /// <summary>Consumes resources for a single shot or pulse and starts cooldown.</summary>
        public bool TryConsumeShot(WeaponDefinition def, float dtForContinuous = 0f)
        {
            float waterCost = dtForContinuous > 0f ? def.WaterCostPerAction * dtForContinuous : def.WaterCostPerAction;
            if (!CanFire(def, waterCost))
            {
                return false;
            }

            if (MaxWater > 0f)
            {
                Water = Mathf.Max(0f, Water - waterCost);
            }

            if (MaxPressure > 0f)
            {
                float pressureCost = dtForContinuous > 0f ? def.PressureCostPerSecond * dtForContinuous : def.PressureCostPerSecond;
                Pressure = Mathf.Max(0f, Pressure - pressureCost);
            }

            if (MaxBattery > 0f)
            {
                float battCost = IsHighOutputActive ? def.BatteryCostPerShot * 1.45f : def.BatteryCostPerShot;
                Battery = Mathf.Max(0f, Battery - battCost);
            }

            if (MaxBatchCount > 0)
            {
                BatchCount = Mathf.Max(0, BatchCount - 1);
            }

            if (def.RequiresPumpBeforeShot)
            {
                IsPumped = false;
            }

            float cd = def.CooldownSeconds;
            if (IsHighOutputActive && def.HighOutputFireRateMultiplier > 1f)
            {
                cd /= def.HighOutputFireRateMultiplier;
            }

            CooldownRemaining = dtForContinuous > 0f ? 0f : cd;
            ChargeNormalized = 0f;
            IsCharging = false;
            return true;
        }

        /// <summary>Manually pumps the weapon to restore pressure and chamber the next shot.</summary>
        public void Pump(float pressureGain)
        {
            IsPumped = true;
            if (MaxPressure > 0f)
            {
                Pressure = Mathf.Min(MaxPressure, Pressure + Mathf.Max(0f, pressureGain));
            }
        }

        /// <summary>Updates manual charge progress (for Syringe, Brass Pichkari, and Slingshot).</summary>
        public void AdvanceCharge(float dt, float maxChargeSeconds)
        {
            IsCharging = true;
            float denom = Mathf.Max(0.1f, maxChargeSeconds);
            ChargeNormalized = Mathf.Clamp01(ChargeNormalized + dt / denom);
        }

        /// <summary>Completes a manual charge and returns its final 0..1 charge factor.</summary>
        public float ReleaseCharge()
        {
            float value = ChargeNormalized;
            ChargeNormalized = 0f;
            IsCharging = false;
            return value;
        }

        /// <summary>Activates temporary high-output mode (Electric / Motorized Water Gun).</summary>
        public bool TryActivateHighOutput(float durationSeconds, float minBatteryRequired = 15f)
        {
            if (MaxBattery > 0f && Battery < minBatteryRequired)
            {
                return false;
            }

            HighOutputRemaining = Mathf.Max(0.1f, durationSeconds);
            return true;
        }

        /// <summary>Gradually or instantly refills water, pressure, battery, and batch charges.</summary>
        public void Refill(float fraction = 1f)
        {
            float clamped = Mathf.Clamp01(fraction);
            Water = Mathf.Min(MaxWater, Water + MaxWater * clamped);
            Pressure = Mathf.Min(MaxPressure, Pressure + MaxPressure * clamped);
            Battery = Mathf.Min(MaxBattery, Battery + MaxBattery * clamped);
            if (clamped >= 0.99f)
            {
                BatchCount = MaxBatchCount;
                IsPumped = true;
            }
        }
    }
}
