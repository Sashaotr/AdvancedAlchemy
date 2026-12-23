using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials
{
    public class GreenPulp : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 12;
            Item.height = 12;
            Item.maxStack = 9999;
            Item.value = 25;
            Item.rare = ItemRarityID.White;
        }

        public override void AddRecipes()
        {

        }
    }
}