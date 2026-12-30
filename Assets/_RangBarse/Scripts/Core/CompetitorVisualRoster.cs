using System.Collections.Generic;
using RangBarse.Color;
using RangBarse.Player;
using UnityEngine;

namespace RangBarse.Core
{
    /// <summary>
    /// Authoritative visual and personality roster for all 12 Holi Battlegrounds competitors:
    /// 1 human player + 11 distinct AI opponents with varied outfits, hairstyles, accessories,
    /// silhouettes, movement styles, and combat personalities.
    /// </summary>
    public static class CompetitorVisualRoster
    {
        private static readonly List<CharacterVisualProfile> AllProfiles = BuildRoster();

        public static IReadOnlyList<CharacterVisualProfile> Profiles => AllProfiles;

        /// <summary>Looks up a competitor profile by id, returning null if unknown.</summary>
        public static CharacterVisualProfile FindById(string competitorId)
        {
            for (int i = 0; i < AllProfiles.Count; i++)
            {
                if (AllProfiles[i].CompetitorId == competitorId)
                {
                    return AllProfiles[i];
                }
            }
            return null;
        }

        private static List<CharacterVisualProfile> BuildRoster()
        {
            return new List<CharacterVisualProfile>(12)
            {
                new CharacterVisualProfile(
                    "You", "You", "White cotton kurta & marigold sash", "Short textured dark hair",
                    "Magenta headband", "White canvas sneakers", RangColor.Magenta,
                    new UnityEngine.Color(0.90f, 0.16f, 0.56f, 1f), new Vector3(1.00f, 1.00f, 1.00f),
                    1.00f, MovementStyleArchetype.Balanced, "Player-controlled protagonist"),

                new CharacterVisualProfile(
                    "Cousin", "Cousin", "Festival T-shirt & casual jeans", "Messy side-part hair",
                    "Yellow bandana", "Bright running sneakers", RangColor.Yellow,
                    new UnityEngine.Color(0.97f, 0.80f, 0.14f, 1f), new Vector3(0.98f, 0.99f, 0.98f),
                    1.04f, MovementStyleArchetype.AgileDasher, "Balloon kiter"),

                new CharacterVisualProfile(
                    "Mira", "Mira", "White linen kurta & embroidered scarf", "High ponytail",
                    "Indigo dupatta & earrings", "Leather sandals", RangColor.Blue,
                    new UnityEngine.Color(0.18f, 0.56f, 0.95f, 1f), new Vector3(0.94f, 0.96f, 0.94f),
                    1.06f, MovementStyleArchetype.TacticalStrafe, "Stream flanker"),

                new CharacterVisualProfile(
                    "Uncle", "Uncle", "Traditional waistcoat over cotton kurta", "Neatly combed grey-flecked hair",
                    "Embroidered collar & glasses", "Brown leather sandals", RangColor.Green,
                    new UnityEngine.Color(0.20f, 0.78f, 0.36f, 1f), new Vector3(1.08f, 1.04f, 1.08f),
                    0.94f, MovementStyleArchetype.SteadyBrawler, "Balcony bucket veteran"),

                new CharacterVisualProfile(
                    "Rohan", "Rohan", "Sleeveless festival tee & cargo joggers", "Spiky crop cut",
                    "Sport wristband", "High-top sneakers", RangColor.Yellow,
                    new UnityEngine.Color(0.98f, 0.65f, 0.08f, 1f), new Vector3(1.03f, 1.05f, 1.01f),
                    1.08f, MovementStyleArchetype.AgileDasher, "Aggressive rusher"),

                new CharacterVisualProfile(
                    "Ananya", "Ananya", "Pastel chikankari kurta & palazzo trousers", "Long braided hair",
                    "Marigold hair clip", "Strappy festival sandals", RangColor.Blue,
                    new UnityEngine.Color(0.22f, 0.72f, 0.95f, 1f), new Vector3(0.93f, 0.95f, 0.93f),
                    1.02f, MovementStyleArchetype.PlayfulHopper, "Mid-range skirmisher"),

                new CharacterVisualProfile(
                    "Vikram", "Vikram", "Denim overshirt over white tee & trousers", "Slicked-back hair",
                    "Aviator sunglasses", "Suede loafers", RangColor.Green,
                    new UnityEngine.Color(0.14f, 0.68f, 0.48f, 1f), new Vector3(1.07f, 1.06f, 1.05f),
                    0.96f, MovementStyleArchetype.SteadyBrawler, "Heavy tank controller"),

                new CharacterVisualProfile(
                    "Priya", "Priya", "Printed Holi graphic tee & light denim", "Wavy shoulder-length hair",
                    "Colourful neck scarf", "Retro trainers", RangColor.Magenta,
                    new UnityEngine.Color(0.95f, 0.30f, 0.62f, 1f), new Vector3(0.95f, 0.97f, 0.95f),
                    1.05f, MovementStyleArchetype.TacticalStrafe, "Precision shooter"),

                new CharacterVisualProfile(
                    "Kabir", "Kabir", "Nehru jacket & slim white churidar", "Curly fade haircut",
                    "Beaded bracelet", "Traditional mojari", RangColor.Blue,
                    new UnityEngine.Color(0.30f, 0.46f, 0.96f, 1f), new Vector3(1.02f, 1.03f, 1.00f),
                    1.01f, MovementStyleArchetype.Balanced, "Opportunistic ambusher"),

                new CharacterVisualProfile(
                    "Neha", "Neha", "Short cotton tunic & festival leggings", "Double buns",
                    "Glitter cheek strips", "Canvas slip-ons", RangColor.Yellow,
                    new UnityEngine.Color(0.95f, 0.86f, 0.22f, 1f), new Vector3(0.92f, 0.93f, 0.92f),
                    1.09f, MovementStyleArchetype.PlayfulHopper, "Quick balloon dodger"),

                new CharacterVisualProfile(
                    "Arjun", "Arjun", "Athletic festival jersey & dark jeans", "Short buzz cut",
                    "Sweatband & watch", "Trail sneakers", RangColor.Magenta,
                    new UnityEngine.Color(0.84f, 0.22f, 0.78f, 1f), new Vector3(1.05f, 1.04f, 1.03f),
                    1.03f, MovementStyleArchetype.TacticalStrafe, "Defensive counter-tagger"),

                new CharacterVisualProfile(
                    "Diya", "Diya", "Bright dupatta over white kurta & trousers", "Half-up flowing hair",
                    "Bangles & round sunglasses", "Embroidered flats", RangColor.Green,
                    new UnityEngine.Color(0.32f, 0.82f, 0.42f, 1f), new Vector3(0.94f, 0.96f, 0.94f),
                    1.04f, MovementStyleArchetype.AgileDasher, "Smoke-screen trickster")
            };
        }
    }
}
