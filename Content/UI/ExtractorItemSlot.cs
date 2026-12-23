using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorItemSlot : UIElement
    {
        public ExtractorTileEntity Entity;

        private readonly int slotIndex;

        private const int SlotContext = ItemSlot.Context.BankItem;

        public ExtractorItemSlot(int slotIndex)
        {
            this.slotIndex = slotIndex;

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
                Vector2 position = GetDimensions().Position();

                if (ContainsPoint(Main.MouseScreen))
                {
                    Main.LocalPlayer.mouseInterface = true;

                    ItemSlot.Handle(
                        ref Entity.slots[slotIndex],
                        SlotContext
                    );
                }

                ItemSlot.Draw(
                    spriteBatch,
                    ref Entity.slots[slotIndex],
                    SlotContext,
                    position
                );
            }
            finally
            {
                Main.inventoryScale = oldScale;
            }
        }
    }
}
