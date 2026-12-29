using AdvancedAlchemy.Content.Items.Materials.Coals;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Tiles.Coals
{
    public class CharcoalFallingProjectile : ModProjectile
    {
        public override string Texture =>
            "AdvancedAlchemy/Assets/Coals/CharcoalFallingProjectile";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockTileItem[Type] =
                new ProjectileID.Sets.FallingBlockTileItemInfo(
                    ModContent.TileType<CharcoalTile>(),
                    ModContent.ItemType<Charcoal>()
                );
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.SiltBall);
        }
    }
}
