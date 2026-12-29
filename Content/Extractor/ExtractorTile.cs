
using AdvancedAlchemy.Content.Extractor.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using System;
using Terraria;
using Terraria.Audio;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ObjectData;

namespace AdvancedAlchemy.Content.Extractor
{
    public class ExtractorTile : ModTile
    {
        public override string Texture =>
            "AdvancedAlchemy/Assets/Extractor/Tiles/ExtractorTile";

        private Asset<Texture2D> defaultTexture;
        private Asset<Texture2D> workingTexture;
        private Asset<Texture2D> bottleTexture;
        private Asset<Texture2D> outputTexture;

        private static readonly int[] CoordinateHeights =
        {
            16, 16, 16, 18
        };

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
            TileObjectData.newTile.CoordinateHeights = CoordinateHeights;
            TileObjectData.newTile.LavaDeath = false;
            TileObjectData.newTile.HookPostPlaceMyPlayer = ModContent.GetInstance<ExtractorTileEntity>().Generic_HookPostPlaceMyPlayer;
            TileObjectData.addTile(Type);

            defaultTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/Extractor/Tiles/ExtractorTile",
                AssetRequestMode.ImmediateLoad
            );

            workingTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/Extractor/Tiles/ExtractorTileWorking",
                AssetRequestMode.ImmediateLoad
            );

            bottleTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/Extractor/Tiles/ExtractorTileBottle",
                AssetRequestMode.ImmediateLoad
            );

            outputTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/Extractor/Tiles/ExtractorTileOutput",
                AssetRequestMode.ImmediateLoad
            );

            LocalizedText name = CreateMapEntryName();
            AddMapEntry(new Color(200, 220, 240), name);
        }

        public override bool PreDraw(int i, int j, SpriteBatch spriteBatch)
        {
            Tile tile = Main.tile[i, j];

            if (!tile.HasTile || tile.TileType != Type)
                return true;

            int frameX = tile.TileFrameX;
            int frameY = tile.TileFrameY;

            int anchorX = i - frameX / 18;
            int anchorY = j - frameY / 18;

            if (!TileEntity.ByPosition.TryGetValue(
                new Point16(anchorX, anchorY),
                out TileEntity tileEntity))
            {
                return true;
            }

            if (tileEntity is not ExtractorTileEntity entity)
                return true;

            Texture2D texture = GetCurrentTexture(entity);

            int row = frameY / 18;

            if (row < 0 || row >= CoordinateHeights.Length)
                return true;

            Rectangle sourceRectangle = new Rectangle(
                frameX,
                frameY,
                16,
                CoordinateHeights[row]
            );

            Vector2 drawOffset = Main.drawToScreen
                ? Vector2.Zero
                : new Vector2(Main.offScreenRange, Main.offScreenRange);

            Vector2 position = new Vector2(
                i * 16f - Main.screenPosition.X,
                j * 16f - Main.screenPosition.Y
            ) + drawOffset;

            spriteBatch.Draw(
                texture,
                position,
                sourceRectangle,
                Lighting.GetColor(i, j)
            );

            return false;
        }

        private Texture2D GetCurrentTexture(ExtractorTileEntity entity)
        {
            if (entity.IsWorking)
                return workingTexture.Value;

            if (HasOutput(entity))
                return outputTexture.Value;

            if (HasBottle(entity))
                return bottleTexture.Value;

            return defaultTexture.Value;
        }

        private static bool HasOutput(ExtractorTileEntity entity)
        {
            return entity.slots != null &&
                   entity.slots.Length > 2 &&
                   entity.slots[2] != null &&
                   !entity.slots[2].IsAir;
        }

        private static bool HasBottle(ExtractorTileEntity entity)
        {
            return entity.slots != null &&
                   entity.slots.Length > 1 &&
                   entity.slots[1] != null &&
                   !entity.slots[1].IsAir &&
                   entity.slots[1].type == ItemID.Bottle;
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

                if (player.sign > -1)
                {
                    SoundEngine.PlaySound(SoundID.MenuClose);
                    player.sign = -1;
                    Main.editSign = false;
                    Main.npcChatText = string.Empty;
                }

                if (Main.editChest)
                {
                    SoundEngine.PlaySound(SoundID.MenuTick);
                    Main.editChest = false;
                    Main.npcChatText = string.Empty;
                }

                if (player.talkNPC > -1)
                {
                    player.SetTalkNPC(-1);
                    Main.npcChatCornerItem = 0;
                    Main.npcChatText = string.Empty;
                }

                ExtractorUISystem.Open(entity);
            }

            return true;
        }
    }
}
