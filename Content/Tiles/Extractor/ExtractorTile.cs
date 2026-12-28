
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;
using AdvancedAlchemy.Content.TileEntities;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.Tiles.Extractor
{
    public class ExtractorTile : ModTile
    {
        public override void SetStaticDefaults()
        {
            Main.tileFrameImportant[Type] = true;
            Main.tileNoAttach[Type] = true;
            Main.tileLavaDeath[Type] = false;
            TileID.Sets.DisableSmartCursor[Type] = true;
            TileID.Sets.IgnoredByNpcStepUp[Type] = true;

            DustType = DustID.Glass;
            HitSound = SoundID.Shatter;

            TileObjectData.newTile.CopyFrom(TileObjectData.Style3x3);
            TileObjectData.newTile.Width = 4;
            TileObjectData.newTile.Height = 4;
            TileObjectData.newTile.CoordinateHeights = new int[] { 16, 16, 16, 18 };
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<ExtractorTileEntity>().Generic_HookPostPlaceMyPlayer;
            TileObjectData.addTile(Type);

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(200, 220, 240), name);
        }

        public override void NumDust(int x, int y, bool fail, ref int num)
        {
            num = fail ? 1 : 3;
        }

        public override bool CanKillTile(int i, int j, ref bool blockDamaged)
        {
            return !ContainsItems(i, j);
        }

        public override bool CanExplode(int i, int j)
        {
            return !ContainsItems(i, j);
        }

        public override bool CanReplace(int i, int j, int tileTypeBeingPlaced)
        {
            return !ContainsItems(i, j);
        }

        private static bool ContainsItems(int i, int j)
        {
            if (!TileEntity.TryGet(i, j, out ExtractorTileEntity entity))
                return false;

            if (entity.slots == null)
                return false;

            for (int slot = 0; slot < entity.slots.Length; slot++)
            {
                Item item = entity.slots[slot];
                if (item != null && !item.IsAir)
                    return true;
            }

            return false;
        }

        public override void KillMultiTile(int i, int j, int frameX, int frameY)
        {
            ModContent.GetInstance<ExtractorTileEntity>().Kill(i, j);
        }

        public override bool RightClick(int i, int j)
        {
            if (TileEntity.TryGet(i, j, out ExtractorTileEntity entity))
            {
                Player player = Main.LocalPlayer;
                Main.mouseRightRelease = false;
                if (player.sign > -1) { SoundEngine.PlaySound(SoundID.MenuClose); player.sign = -1; Main.editSign = false; Main.npcChatText = string.Empty; }
                if (Main.editChest) { SoundEngine.PlaySound(SoundID.MenuTick); Main.editChest = false; Main.npcChatText = string.Empty; }
                if (player.talkNPC > -1) { player.SetTalkNPC(-1); Main.npcChatCornerItem = 0; Main.npcChatText = string.Empty; }

                ExtractorUISystem.Open(entity);
            }
            return true;
        }
    }
}
