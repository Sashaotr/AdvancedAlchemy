
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorItemSlot : UIElement
    {
        public ExtractorTileEntity Entity;

        private readonly int slotIndex;
        private readonly bool isOutputSlot;
        private readonly Asset<Texture2D> backgroundTexture;

        private const int SlotContext = ItemSlot.Context.BankItem;

        public ExtractorItemSlot(int slotIndex, string backgroundTexturePath, bool isOutputSlot)
        {
            this.slotIndex = slotIndex;
            this.isOutputSlot = isOutputSlot;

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
                bool isMouseOver = ContainsPoint(Main.MouseScreen);

                spriteBatch.Draw(backgroundTexture.Value, dimensions, Color.White);

                if (isMouseOver)
                {
                    Main.LocalPlayer.mouseInterface = true;

                    Item slotItem = Entity.slots[slotIndex];
                    bool canInteract = !isOutputSlot || Main.mouseItem.IsAir;

                    if (isOutputSlot && !Main.mouseItem.IsAir && !slotItem.IsAir)
                    {
                        canInteract = Main.mouseItem.type == slotItem.type &&
                                      ItemLoader.CanStack(Main.mouseItem, slotItem);
                    }

                    if (canInteract)
                    {
                        ItemSlot.Handle(
                            ref Entity.slots[slotIndex],
                            SlotContext
                        );
                    }
                }

                // Keep Terraria item drawing and hide only its default slot background.
                Color oldInventoryBack = Main.inventoryBack;
                Main.inventoryBack = Color.Transparent;

                try
                {
                    ItemSlot.Draw(
                        spriteBatch,
                        ref Entity.slots[slotIndex],
                        SlotContext,
                        GetDimensions().Position()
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
