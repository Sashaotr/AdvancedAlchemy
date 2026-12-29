using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials.Coals;

namespace AdvancedAlchemy.Content.Tiles.Coals
{
    public class AnthraciteOreTile : ModTile
    {
        public override string Texture =>
            "AdvancedAlchemy/Assets/Coals/AnthraciteOreTile";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;
            Main.tileMergeDirt[Type] = true;
            Main.tileSpelunker[Type] = true;
            Main.tileOreFinderPriority[Type] = 2;

            TileID.Sets.Ore[Type] = true;
            TileID.Sets.OreMergesWithMud[Type] = true;

            DustType = DustID.Stone;
            HitSound = SoundID.Tink;
            MinPick = 40;
            MineResist = 1f;
            VanillaFallbackOnModDeletion = TileID.Stone;

            AddMapEntry(new Color(25, 20, 20), CreateMapEntryName());
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<Anthracite>());
        }
    }
}
