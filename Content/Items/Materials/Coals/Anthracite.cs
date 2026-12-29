using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Tiles.Coals;

namespace AdvancedAlchemy.Content.Items.Materials.Coals
{
    public class Anthracite : ModItem
    {
        public override void SetDefaults()
        {
            Item.DefaultToPlaceableTile(
                ModContent.TileType<AnthraciteOreTile>()
            );

            Item.width = 16;
            Item.height = 16;
            Item.maxStack = 9999;
            Item.value = 150;
            Item.rare = ItemRarityID.White;
        }
    }
}
