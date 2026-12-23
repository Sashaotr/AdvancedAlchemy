using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials.Masses
{
    public abstract class FlowerMass : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 6;
            Item.height = 8;
            Item.maxStack = 9999;
            Item.value = 20;
            Item.rare = ItemRarityID.Blue;
        }

        public override void AddRecipes()
        {
            CreateRecipe(3)
                .AddIngredient(PressIngredient, 2)
                .AddTile(ModContent.TileType<Tiles.FlowerPressTile>())
                .Register();

            CreateRecipe(2)
                .AddIngredient(PressIngredient, 1)
                .AddTile(ModContent.TileType<Tiles.SteelPressTile>())
                .Register();
        }

        public abstract int PressIngredient { get; }
    }
}