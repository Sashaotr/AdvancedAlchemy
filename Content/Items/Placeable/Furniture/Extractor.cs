using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Extractor;

namespace AdvancedAlchemy.Content.Items.Placeable.Furniture
{
    public class Extractor : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<ExtractorTile>());
            Item.width = 34;
            Item.height = 32;
            Item.value = 2000;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Materials.SteelBar>(15)
                .AddIngredient(ItemID.TungstenBar, 2)
                .AddIngredient(ItemID.Glass, 10)
                .AddIngredient(ItemID.CopperBar, 5)
                .AddRecipeGroup(RecipeGroupID.Wood, 8)
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
}