using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials.Coals
{
    public class Anthracite : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 32;
            Item.height = 32;
            Item.maxStack = 9999;
            Item.value = 150;
            Item.rare = ItemRarityID.Blue;
        }
    }
}
