using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorUIState : UIState
    {
        public ExtractorTileEntity ActiveEntity;

        private UIPanel panel;
        private ExtractorItemSlot massSlot;
        private ExtractorItemSlot bottleSlot;
        private ExtractorItemSlot extractSlot;
        private ExtractorItemSlot pulpSlot;

        public override void OnInitialize()
        {
            panel = new UIPanel();

            panel.Width.Set(430f, 0f);
            panel.Height.Set(200f, 0f);
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;

            Append(panel);

            UIText inputLabel = new UIText("INPUT");
            inputLabel.Left.Set(48f, 0f);
            inputLabel.Top.Set(12f, 0f);
            panel.Append(inputLabel);

            UIText outputLabel = new UIText("OUTPUT");
            outputLabel.Left.Set(330f, 0f);
            outputLabel.Top.Set(12f, 0f);
            panel.Append(outputLabel);

            massSlot = new ExtractorItemSlot(0);
            massSlot.Left.Set(45f, 0f);
            massSlot.Top.Set(42f, 0f);
            panel.Append(massSlot);

            bottleSlot = new ExtractorItemSlot(1);
            bottleSlot.Left.Set(45f, 0f);
            bottleSlot.Top.Set(112f, 0f);
            panel.Append(bottleSlot);

            UIText arrow = new UIText("---->");
            arrow.Left.Set(185f, 0f);
            arrow.Top.Set(85f, 0f);
            panel.Append(arrow);

            extractSlot = new ExtractorItemSlot(2);
            extractSlot.Left.Set(330f, 0f);
            extractSlot.Top.Set(42f, 0f);
            panel.Append(extractSlot);

            pulpSlot = new ExtractorItemSlot(3);
            pulpSlot.Left.Set(330f, 0f);
            pulpSlot.Top.Set(112f, 0f);
            panel.Append(pulpSlot);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            massSlot.Entity = ActiveEntity;
            bottleSlot.Entity = ActiveEntity;
            extractSlot.Entity = ActiveEntity;
            pulpSlot.Entity = ActiveEntity;

            if (ActiveEntity == null && Main.playerInventory)
                Main.playerInventory = false;
        }
    }
}
