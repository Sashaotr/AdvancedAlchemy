using Terraria;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials.Coals;

namespace AdvancedAlchemy.Content.Systems
{
    public class CoalRecipeGroupSystem : ModSystem
    {
        public static RecipeGroup BetterCoalGroup;

        public override void Unload()
        {
            BetterCoalGroup = null;
        }

        public override void AddRecipeGroups()
        {
            BetterCoalGroup = new RecipeGroup(
                () => $"{Language.GetTextValue("LegacyMisc.37")} {Lang.GetItemNameValue(ModContent.ItemType<Coke>())}",
                ModContent.ItemType<Coke>(),
                ModContent.ItemType<Anthracite>()
            );
            RecipeGroup.RegisterGroup("AdvancedAlchemy:BetterCoal", BetterCoalGroup);
        }
    }
}
