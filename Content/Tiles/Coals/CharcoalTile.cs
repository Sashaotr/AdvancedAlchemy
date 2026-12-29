using AdvancedAlchemy.Content.Items.Materials.Coals;
using Microsoft.Xna.Framework;
using System;
using System.Collections.Generic;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Tiles.Coals
{
    public class CharcoalTile : ModTile
    {
        public override string Texture =>
            "AdvancedAlchemy/Content/Items/Materials/Coals/Charcoal";

        public override void SetStaticDefaults()
        {
            Main.tileSolid[Type] = true;
            Main.tileBlockLight[Type] = true;

            TileID.Sets.Falling[Type] = true;
            TileID.Sets.FallingBlockProjectile[Type] =
                new TileID.Sets.FallingBlockProjectileInfo(
                    ModContent.ProjectileType<CharcoalFallingProjectile>(),
                    10
                );

            DustType = DustID.Stone;
            HitSound = SoundID.Tink;

            AddMapEntry(new Color(45, 40, 38), CreateMapEntryName());
        }

        public override IEnumerable<Item> GetItemDrops(int i, int j)
        {
            yield return new Item(ModContent.ItemType<Charcoal>());
        }
    }
}
