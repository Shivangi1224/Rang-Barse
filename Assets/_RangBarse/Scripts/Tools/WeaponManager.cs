using System;
using System.Collections.Generic;
using UnityEngine;

namespace RangBarse.Tools
{
    /// <summary>
    /// Manages <see cref="WeaponDefinition"/> ScriptableObject catalogs and bridges them
    /// to the existing <see cref="ToolController"/> without replacing its input or locking logic.
    /// </summary>
    public class WeaponManager : MonoBehaviour
    {
        [SerializeField] private ToolController toolController;
        [SerializeField] private List<WeaponDefinition> weaponCatalog = new List<WeaponDefinition>();

        private readonly Dictionary<WeaponRuleType, WeaponDefinition> byRule = new Dictionary<WeaponRuleType, WeaponDefinition>();
        private readonly Dictionary<ToolType, WeaponDefinition> byTool = new Dictionary<ToolType, WeaponDefinition>();
        private WeaponDefinition activeWeapon;

        /// <summary>Raised when the active <see cref="WeaponDefinition"/> changes.</summary>
        public event Action<WeaponDefinition> OnActiveWeaponChanged;

        public WeaponDefinition ActiveWeapon => activeWeapon;
        public IReadOnlyList<WeaponDefinition> WeaponCatalog => weaponCatalog;

        private void Awake()
        {
            RebuildLookup();
            if (toolController != null)
            {
                toolController.OnToolChanged += HandleToolChanged;
            }
        }

        private void OnDestroy()
        {
            if (toolController != null)
            {
                toolController.OnToolChanged -= HandleToolChanged;
            }
        }

        /// <summary>Registers a weapon definition at runtime.</summary>
        public void RegisterWeapon(WeaponDefinition definition)
        {
            if (definition == null)
            {
                return;
            }

            if (!weaponCatalog.Contains(definition))
            {
                weaponCatalog.Add(definition);
            }

            byRule[definition.RuleType] = definition;
            if (!byTool.ContainsKey(definition.BaseToolType))
            {
                byTool[definition.BaseToolType] = definition;
            }
        }

        /// <summary>Looks up a weapon definition matching a Secret Colour War rule card.</summary>
        public WeaponDefinition GetByRule(WeaponRuleType ruleType)
        {
            return byRule.TryGetValue(ruleType, out WeaponDefinition def) ? def : null;
        }

        /// <summary>Looks up the default weapon definition for a Classic tool slot.</summary>
        public WeaponDefinition GetByTool(ToolType toolType)
        {
            return byTool.TryGetValue(toolType, out WeaponDefinition def) ? def : null;
        }

        /// <summary>Activates a specific <see cref="WeaponDefinition"/> and syncs the underlying tool slot.</summary>
        public void EquipWeapon(WeaponDefinition definition)
        {
            if (definition == null || activeWeapon == definition)
            {
                return;
            }

            activeWeapon = definition;
            if (toolController != null && toolController.IsToolUnlocked(definition.BaseToolType))
            {
                toolController.SelectTool(definition.BaseToolType);
            }

            OnActiveWeaponChanged?.Invoke(activeWeapon);
        }

        /// <summary>Rebuilds fast lookup tables from <see cref="weaponCatalog"/>.</summary>
        public void RebuildLookup()
        {
            byRule.Clear();
            byTool.Clear();

            for (int i = 0; i < weaponCatalog.Count; i++)
            {
                WeaponDefinition def = weaponCatalog[i];
                if (def == null)
                {
                    continue;
                }

                byRule[def.RuleType] = def;
                if (!byTool.ContainsKey(def.BaseToolType))
                {
                    byTool[def.BaseToolType] = def;
                }
            }
        }

        private void HandleToolChanged(ToolType toolType)
        {
            WeaponDefinition def = GetByTool(toolType);
            if (def != null && activeWeapon != def)
            {
                activeWeapon = def;
                OnActiveWeaponChanged?.Invoke(activeWeapon);
            }
        }
    }
}
