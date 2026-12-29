using System.Collections.Generic;
using RangBarse.Tools;
using UnityEngine;

namespace RangBarse.UI
{
    /// <summary>
    /// The seven inventory categories covering all 33 Rang Barse equipment items.
    /// </summary>
    public enum EquipmentCategory
    {
        WaterWeapons = 0,
        BalloonWeapons = 1,
        GulalWeapons = 2,
        SmokeAndFog = 3,
        PaintAndFoam = 4,
        Wearables = 5,
        UtilityEquipment = 6
    }

    /// <summary>
    /// Immutable UI metadata descriptor for one of the 33 festival equipment items.
    /// </summary>
    public sealed class EquipmentCatalogEntry
    {
        public int ItemNumber { get; }
        public string Name { get; }
        public string ShortCode { get; }
        public string Description { get; }
        public string ResourceInfo { get; }
        public EquipmentCategory Category { get; }
        public UnityEngine.Color AccentColor { get; }
        public WaterWeaponType WaterType { get; }
        public ColourWeaponType ColourType { get; }
        public WearableItemType WearableType { get; }

        public EquipmentCatalogEntry(
            int itemNumber,
            string name,
            string shortCode,
            string description,
            string resourceInfo,
            EquipmentCategory category,
            UnityEngine.Color accentColor,
            WaterWeaponType waterType = WaterWeaponType.None,
            ColourWeaponType colourType = ColourWeaponType.None,
            WearableItemType wearableType = WearableItemType.None)
        {
            ItemNumber = itemNumber;
            Name = name;
            ShortCode = shortCode;
            Description = description;
            ResourceInfo = resourceInfo;
            Category = category;
            AccentColor = accentColor;
            WaterType = waterType;
            ColourType = colourType;
            WearableType = wearableType;
        }
    }

    /// <summary>
    /// Authoritative catalog of all 33 Rang Barse equipment items mapped to 7 categories.
    /// </summary>
    public static class EquipmentCatalog
    {
        private static readonly string[] CategoryLabels =
        {
            "Water Weapons",
            "Balloon Weapons",
            "Gulal Weapons",
            "Smoke & Fog",
            "Paint & Foam",
            "Wearables",
            "Utility Equipment"
        };

        private static readonly List<EquipmentCatalogEntry> AllEntries = BuildCatalog();

        public static IReadOnlyList<EquipmentCatalogEntry> Entries => AllEntries;
        public static int CategoryCount => CategoryLabels.Length;

        public static string GetCategoryLabel(EquipmentCategory category)
        {
            int idx = (int)category;
            return idx >= 0 && idx < CategoryLabels.Length ? CategoryLabels[idx] : "Equipment";
        }

        /// <summary>Returns all catalog entries belonging to the requested category.</summary>
        public static void FillCategory(EquipmentCategory category, List<EquipmentCatalogEntry> target)
        {
            target.Clear();
            for (int i = 0; i < AllEntries.Count; i++)
            {
                if (AllEntries[i].Category == category)
                {
                    target.Add(AllEntries[i]);
                }
            }
        }

        private static List<EquipmentCatalogEntry> BuildCatalog()
        {
            UnityEngine.Color cyan = FestivalUIPalette.VibrantCyan;
            UnityEngine.Color pink = FestivalUIPalette.FestivalPink;
            UnityEngine.Color gold = FestivalUIPalette.Marigold;
            UnityEngine.Color violet = FestivalUIPalette.RichViolet;
            UnityEngine.Color green = FestivalUIPalette.EmeraldStatus;

            return new List<EquipmentCatalogEntry>(33)
            {
                // 1. Water Weapons (7)
                new EquipmentCatalogEntry(1, "Syringe Pichkari", "SY", "Classic plunger pichkari with crisp long-range burst jets.", "Water: 100 | Range: 18m | CD: 0.45s", EquipmentCategory.WaterWeapons, cyan, waterType: WaterWeaponType.SyringePichkari),
                new EquipmentCatalogEntry(2, "Pump-Action Water Gun", "PA", "Build manual pressure with pumps for punchier steady streams.", "Water: 100 | Pressure: 100 | Burst", EquipmentCategory.WaterWeapons, cyan, waterType: WaterWeaponType.PumpActionWaterGun),
                new EquipmentCatalogEntry(3, "Pressure-Tank Water Gun", "PT", "Pressurized tank sustaining smooth high-arc water jets.", "Water: 140 | Pressure: 120 | Hold", EquipmentCategory.WaterWeapons, cyan, waterType: WaterWeaponType.PressureTankWaterGun),
                new EquipmentCatalogEntry(4, "Backpack-Tank Pichkari", "BT", "High-capacity festival reservoir for extended courtyard runs.", "Water: 240 | Refill: Well 2s", EquipmentCategory.WaterWeapons, cyan, waterType: WaterWeaponType.BackpackTankPichkari),
                new EquipmentCatalogEntry(5, "Electric Motorized Gun", "EM", "Battery-driven rapid pulses with short high-output burst.", "Battery: 100% | Auto Pulse", EquipmentCategory.WaterWeapons, cyan, waterType: WaterWeaponType.ElectricMotorizedGun),
                new EquipmentCatalogEntry(6, "Metal Brass Pichkari", "MB", "Heritage brass barrel: charge up for a heavy soaking stream.", "Water: 120 | Charge Shot", EquipmentCategory.WaterWeapons, gold, waterType: WaterWeaponType.MetalBrassPichkari),
                new EquipmentCatalogEntry(7, "Character Novelty Pichkari", "CN", "Playful multi-nozzle sprayer ideal for wide splashes.", "Water: 110 | Multi-Stream", EquipmentCategory.WaterWeapons, pink, waterType: WaterWeaponType.CharacterNoveltyPichkari),

                // 2. Balloon Weapons (3)
                new EquipmentCatalogEntry(8, "Water Balloons", "WB", "Arc-thrown balloons that burst into a colour-waking splash.", "Batch: 4 | CD: 1.1s | Radius: 3.6m", EquipmentCategory.BalloonWeapons, cyan, waterType: WaterWeaponType.WaterBalloons),
                new EquipmentCatalogEntry(9, "Quick-Fill Balloon Bunch", "QB", "Cluster of rapid-deploy balloons for sweeping balcony zones.", "Batch: 6 | Rapid Deploy", EquipmentCategory.BalloonWeapons, cyan, waterType: WaterWeaponType.QuickFillBalloonBunch),
                new EquipmentCatalogEntry(10, "Water Balloon Slingshot", "SL", "Charged launcher sending balloons across the entire courtyard.", "Batch: 4 | Long Arc Charge", EquipmentCategory.BalloonWeapons, gold, waterType: WaterWeaponType.WaterBalloonSlingshot),

                // 3. Gulal Weapons (8)
                new EquipmentCatalogEntry(12, "Gulal Cylinder Extinguisher", "GC", "Wide pressurized cone carpeting walls and cloths in dry gulal.", "Powder: 100 | Pressure: 100 | Cone 28 deg", EquipmentCategory.GulalWeapons, pink, colourType: ColourWeaponType.GulalCylinderExtinguisher),
                new EquipmentCatalogEntry(13, "Gulal Shot Pyro Burst", "GS", "Vibrant directional burst of thick festive colour powder.", "Powder: 60 | Heavy Dust 0.45", EquipmentCategory.GulalWeapons, pink, colourType: ColourWeaponType.GulalShotPyroBurst),
                new EquipmentCatalogEntry(14, "Gulal Popper Confetti Cannon", "PC", "Celebratory confetti-and-powder fan burst for crowd flair.", "Charges: 6 | Wide Spread", EquipmentCategory.GulalWeapons, gold, colourType: ColourWeaponType.GulalPopperConfettiCannon),
                new EquipmentCatalogEntry(15, "Gulal Spray Bottle", "SB", "Nimble close-range mist for quick subtle markings.", "Powder: 80 | Fast CD: 0.30s", EquipmentCategory.GulalWeapons, pink, colourType: ColourWeaponType.GulalSprayBottle),
                new EquipmentCatalogEntry(16, "Gulal Gun Air Blaster", "AB", "Compressed-air gulal orb projector with clean mid-range reach.", "Powder: 90 | Range: 12m", EquipmentCategory.GulalWeapons, pink, colourType: ColourWeaponType.GulalGunAirBlaster),
                new EquipmentCatalogEntry(17, "Gulal Bomb Pod", "BP", "Throwable pod that expands into a lingering colour cloud.", "Pods: 4 | Obscures AI Sight", EquipmentCategory.GulalWeapons, violet, colourType: ColourWeaponType.GulalBombPod),
                new EquipmentCatalogEntry(18, "Reusable Gulal Ball", "RB", "Bouncy cloth colour ball you can retrieve and throw again.", "Ammo: 1 (Reusable) | Range: 16m", EquipmentCategory.GulalWeapons, pink, colourType: ColourWeaponType.ReusableGulalBall),
                new EquipmentCatalogEntry(24, "Herbal Gulal Handful", "HG", "Gentle traditional dry powder pouch for authentic cheek tags.", "Powder: 100 | Dust: 0.34", EquipmentCategory.GulalWeapons, green, colourType: ColourWeaponType.HerbalGulalDryColor),

                // 4. Smoke & Fog (3)
                new EquipmentCatalogEntry(19, "Color Smoke Stick", "SS", "Handheld plume leaving a vivid trail that softens sightlines.", "Charge: 100 | AI Sight Screen", EquipmentCategory.SmokeAndFog, violet, colourType: ColourWeaponType.ColorFogSmokeStick),
                new EquipmentCatalogEntry(20, "Color Smoke Bomb", "SM", "Tossable canister creating a wide tactical veil of colour.", "Bombs: 3 | Radius: 4.2m", EquipmentCategory.SmokeAndFog, violet, colourType: ColourWeaponType.ColorSmokeBomb),
                new EquipmentCatalogEntry(21, "Color Fog Gun", "FG", "Directional fog stream obscuring lanes across balconies.", "Charge: 100 | Range: 11m", EquipmentCategory.SmokeAndFog, violet, colourType: ColourWeaponType.ColorFogGun),

                // 5. Paint & Foam (4)
                new EquipmentCatalogEntry(22, "Liquid Color Spray Can", "LC", "Precise pressurized paint mist with high pigment retention.", "Can: 100 | Fast CD: 0.25s", EquipmentCategory.PaintAndFoam, gold, colourType: ColourWeaponType.LiquidColorSprayCan),
                new EquipmentCatalogEntry(23, "Snow Foam Spray Can", "SF", "Fluffy white-bright foam coating that sticks over festival outfits.", "Can: 100 | Broad Coat", EquipmentCategory.PaintAndFoam, cyan, colourType: ColourWeaponType.SnowFoamSprayCan),
                new EquipmentCatalogEntry(25, "Liquid / Paste Color", "LP", "Rich traditional colour paste applied at close quarters.", "Paste: 80 | Heavy Coat 0.50", EquipmentCategory.PaintAndFoam, pink, colourType: ColourWeaponType.LiquidPasteColor),
                new EquipmentCatalogEntry(26, "UV / Neon Glow Paint", "UV", "Luminous festival body paint granting extra Style flair.", "Charge: 60 | UV Glow Bonus", EquipmentCategory.PaintAndFoam, violet, colourType: ColourWeaponType.UvNeonGlowBodyPaint),

                // 6. Wearables (5)
                new EquipmentCatalogEntry(27, "Face Paint / Glitter Gel", "FP", "Bright festive cheek shimmer adding extra Style presence.", "Slot: Face | +12 Style", EquipmentCategory.Wearables, pink, wearableType: WearableItemType.FacePaintGlitterGel),
                new EquipmentCatalogEntry(29, "Holi Wig", "HW", "Colourful disguise wig that lowers distant bot recognition.", "Slot: Head | +10 Style | Disguise", EquipmentCategory.Wearables, gold, wearableType: WearableItemType.HoliWig),
                new EquipmentCatalogEntry(30, "Holi Mask", "HM", "Playful festival mask hiding identity at medium range.", "Slot: Face | +8 Style | Disguise", EquipmentCategory.Wearables, green, wearableType: WearableItemType.HoliMask),
                new EquipmentCatalogEntry(31, "Holi Hat / Cap", "HH", "Festive sun cap combining courtyard comfort with subtle disguise.", "Slot: Head | +8 Style", EquipmentCategory.Wearables, gold, wearableType: WearableItemType.HoliHatCap),
                new EquipmentCatalogEntry(33, "Protective Goggles", "PG", "Clears lens splatter and boosts visibility inside colour fog.", "Slot: Eyes | +5 Style | Clear View", EquipmentCategory.Wearables, cyan, wearableType: WearableItemType.ProtectiveGoggles),

                // 7. Utility Equipment (3)
                new EquipmentCatalogEntry(11, "Water Balloon Pump Filler", "PF", "Rapid courtyard pump station tool for topping up balloons.", "Charge: 100 | Balloon Refill", EquipmentCategory.UtilityEquipment, cyan, colourType: ColourWeaponType.WaterBalloonPumpFiller),
                new EquipmentCatalogEntry(28, "Color Magic Water Tablet", "WT", "Dissolves to tint your water supply blue for colour rules.", "Slot: Additive | +4 Style", EquipmentCategory.UtilityEquipment, cyan, wearableType: WearableItemType.ColorMagicWaterTablet),
                new EquipmentCatalogEntry(32, "Party Blowout / Whistle", "PW", "Press V to cheer, distract nearby bots, and raise spirits.", "Slot: Sound | 14m Radius | +6 Style", EquipmentCategory.UtilityEquipment, gold, wearableType: WearableItemType.PartyBlowoutWhistle)
            };
        }
    }
}
