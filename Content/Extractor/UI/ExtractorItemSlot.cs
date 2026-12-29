using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.Extractor.UI
{
    public class ExtractorItemSlot : UIElement
    {
        public ExtractorTileEntity Entity;

        private readonly int slotIndex;
        private readonly bool isOutputSlot;
        private readonly bool isFuelSlot;
        private readonly Asset<Texture2D> backgroundTexture;

        private const int SlotContext = ItemSlot.Context.BankItem;

        public ExtractorItemSlot(
            int slotIndex,
            string backgroundTexturePath,
            bool isOutputSlot,
            bool isFuelSlot = false)
        {
            this.slotIndex = slotIndex;
            this.isOutputSlot = isOutputSlot;
            this.isFuelSlot = isFuelSlot;

            backgroundTexture = ModContent.Request<Texture2D>(
                backgroundTexturePath,
                AssetRequestMode.ImmediateLoad
            );

            Width.Set(52f, 0f);
            Height.Set(52f, 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (Entity == null || Entity.slots == null)
                return;

            if (slotIndex < 0 || slotIndex >= Entity.slots.Length)
                return;

            if (Entity.slots[slotIndex] == null)
                Entity.slots[slotIndex] = new Item();

            float oldScale = Main.inventoryScale;
            Main.inventoryScale = 1f;

            try
            {
                Rectangle dimensions = GetDimensions().ToRectangle();
                Vector2 position = GetDimensions().Position();

                spriteBatch.Draw(
                    backgroundTexture.Value,
                    dimensions,
                    Color.White
                );

                if (ContainsPoint(Main.MouseScreen))
                {
                    Main.LocalPlayer.mouseInterface = true;

                    if (!isOutputSlot || Main.mouseItem.IsAir)
                    {
                        if (isFuelSlot)
                        {
                            Item originalSlot = Entity.slots[slotIndex].Clone();
                            Item originalMouseItem = Main.mouseItem.Clone();

                            ItemSlot.Handle(
                                ref Entity.slots[slotIndex],
                                SlotContext
                            );

                            Item currentSlot = Entity.slots[slotIndex];

                            if (!currentSlot.IsAir &&
                                !ExtractorFuel.IsFuel(currentSlot.type))
                            {
                                Entity.slots[slotIndex] = originalSlot;
                                Main.mouseItem = originalMouseItem;
                            }
                        }
                        else
                        {
                            ItemSlot.Handle(
                                ref Entity.slots[slotIndex],
                                SlotContext
                            );
                        }
                    }
                }

                Color oldInventoryBack = Main.inventoryBack;
                Main.inventoryBack = Color.Transparent;

                try
                {
                    ItemSlot.Draw(
                        spriteBatch,
                        ref Entity.slots[slotIndex],
                        SlotContext,
                        position
                    );
                }
                finally
                {
                    Main.inventoryBack = oldInventoryBack;
                }
            }
            finally
            {
                Main.inventoryScale = oldScale;
            }
        }
    }
}