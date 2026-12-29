using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Tiles.Coals;

namespace AdvancedAlchemy.Content.Items.Materials.Coals
{
    public class Charcoal : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<CharcoalTile>());

            Item.width = 16;
            Item.height = 16;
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
