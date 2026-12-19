using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Placeable.Furniture
{
	public class FlowerPress : ModItem
	{
		public override void SetDefaults() 
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.FlowerPressTile>());
            Item.width = 28;
            Item.height = 42;
            Item.value = 150;
		}

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup) {
			itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
		}

		public override void AddRecipes() {
            CreateRecipe()
                .AddRecipeGroup(RecipeGroupID.Wood, 15)
                .AddIngredient(ItemID.StoneBlock, 10)
                .AddIngredient(ItemID.CopperBar, 2)
                .AddTile(TileID.HeavyWorkBench)
                .Register();
        }
	}
}
