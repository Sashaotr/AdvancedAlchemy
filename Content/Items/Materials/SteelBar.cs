using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.Items.Materials
{
    public class SteelBar : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.value = 200;
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient(ItemID.IronBar, 2)
                .AddRecipeGroup(CoalRecipeGroupSystem.BetterCoalGroup)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}