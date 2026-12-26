using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials.Coals
{
    public class Charcoal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.value = 50;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddTile(TileID.Furnaces)
                .Register();
        }
    }
}