using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials
{
    public class Coal : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 8;
            Item.height = 8;
            Item.maxStack = 9999;
            Item.value = 50;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 2)
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}