using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials.Coals;

namespace AdvancedAlchemy.Content.Extractor
{
    public static class ExtractorFuel
    {
        public const int CharcoalBurnTime = 600;
        public const int CokeBurnTime = 1200;
        public const int AnthraciteBurnTime = 900;

        public const float CharcoalSpeedMultiplier = 1f;
        public const float CokeSpeedMultiplier = 2f;
        public const float AnthraciteSpeedMultiplier = 3f;

        public static bool IsFuel(int itemType)
        {
            return TryGetFuelData(itemType, out _, out _);
        }

        public static bool TryGetFuelData(
            int itemType,
            out int burnTime,
            out float speedMultiplier)
        {
            if (itemType == ModContent.ItemType<Charcoal>())
            {
                burnTime = CharcoalBurnTime;
                speedMultiplier = CharcoalSpeedMultiplier;
                return true;
            }

            if (itemType == ModContent.ItemType<Coke>())
            {
                burnTime = CokeBurnTime;
                speedMultiplier = CokeSpeedMultiplier;
                return true;
            }

            if (itemType == ModContent.ItemType<Anthracite>())
            {
                burnTime = AnthraciteBurnTime;
                speedMultiplier = AnthraciteSpeedMultiplier;
                return true;
            }

            burnTime = 0;
            speedMultiplier = 0f;
            return false;
        }
    }
}