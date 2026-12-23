using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Items.Materials.Extracts
{
    public abstract class Extract : ModItem
    {
        public override void SetDefaults()
        {
            Item.width = 10;
            Item.height = 13;
            Item.maxStack = 99;
            Item.value = 500;
            Item.rare = ItemRarityID.Orange;
        }

        public abstract int SourceMassType { get; }
    }
}