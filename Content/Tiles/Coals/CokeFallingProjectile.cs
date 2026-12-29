using AdvancedAlchemy.Content.Items.Materials.Coals;
using System;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.Tiles.Coals
{
    public class CokeFallingProjectile : ModProjectile
    {
        public override string Texture =>
            "AdvancedAlchemy/Assets/Coals/CokeFallingProjectile";

        public override void SetStaticDefaults()
        {
            ProjectileID.Sets.FallingBlockTileItem[Type] =
                new ProjectileID.Sets.FallingBlockTileItemInfo(
                    ModContent.TileType<CokeTile>(),
                    ModContent.ItemType<Coke>()
                );
        }

        public override void SetDefaults()
        {
            Projectile.CloneDefaults(ProjectileID.SiltBall);
        }
    }
}
