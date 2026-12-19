using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Placeable.Furniture
{
    public class SteelPress : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(ModContent.TileType<Tiles.SteelPressTile>());
            Item.width = 28;
            Item.height = 42;
            Item.value = 500;
        }

        public override void ModifyResearchSorting(ref ContentSamples.CreativeHelper.ItemGroup itemGroup)
        {
            itemGroup = ContentSamples.CreativeHelper.ItemGroup.CraftingObjects;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<FlowerPress>()
                .AddIngredient<Materials.SteelBar>(2)
                .AddIngredient(ItemID.LivingWoodWand)
                .AddIngredient(ItemID.LeafWand)
                .AddTile(TileID.LivingLoom)
                .Register();
        }
    }
}