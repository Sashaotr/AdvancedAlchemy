using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials.Coals
{
    public class Coke : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.value = 100;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {
            CreateRecipe()
                .AddIngredient<Charcoal>()
                .AddTile(TileID.Hellforge)
                .Register();
        }
    }
}