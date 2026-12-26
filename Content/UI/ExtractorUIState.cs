
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.GameContent.UI.Elements;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorUIState : UIState
    {
        public ExtractorTileEntity ActiveEntity;

        private UIElement panel;
        private ExtractorItemSlot massSlot;
        private ExtractorItemSlot bottleSlot;
        private ExtractorItemSlot extractSlot;
        private ExtractorItemSlot pulpSlot;
        private TextureProgressBar progressBar;

        public override void OnInitialize()
        {
            Asset<Texture2D> panelTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/UI/ExtractorPanel",
                AssetRequestMode.ImmediateLoad
            );

            panel = new ExtractorPanel(panelTexture);

            panel.Width.Set(520f, 0f);
            panel.Height.Set(520f, 0f);
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            panel.SetPadding(12f);

            Append(panel);

            massSlot = new ExtractorItemSlot(
                0,
                "AdvancedAlchemy/Assets/UI/Slots/MassInputSlot",
                false
            );
            massSlot.Left.Set(92f, 0f);
            massSlot.Top.Set(30f, 0f);
            panel.Append(massSlot);

            bottleSlot = new ExtractorItemSlot(
                1,
                "AdvancedAlchemy/Assets/UI/Slots/BottleInputSlot",
                false
            );
            bottleSlot.Left.Set(398f, 0f);
            bottleSlot.Top.Set(290f, 0f);
            panel.Append(bottleSlot);

            progressBar = new TextureProgressBar(
                "AdvancedAlchemy/Assets/UI/Progress/ExtractorArrowBackground",
                "AdvancedAlchemy/Assets/UI/Progress/ExtractorArrowFill"
            );
            progressBar.Width.Set(128f, 0f);
            progressBar.Height.Set(32f, 0f);
            progressBar.Left.Set(220f, 0f);
            progressBar.Top.Set(120f, 0f);
            panel.Append(progressBar);

            extractSlot = new ExtractorItemSlot(
                2,
                "AdvancedAlchemy/Assets/UI/Slots/ExtractOutputSlot",
                true
            );
            extractSlot.Left.Set(398f, 0f);
            extractSlot.Top.Set(380f, 0f);
            panel.Append(extractSlot);

            pulpSlot = new ExtractorItemSlot(
                3,
                "AdvancedAlchemy/Assets/UI/Slots/GreenPulpOutputSlot",
                true
            );
            pulpSlot.Left.Set(256f, 0f);
            pulpSlot.Top.Set(372f, 0f);
            panel.Append(pulpSlot);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            massSlot.Entity = ActiveEntity;
            bottleSlot.Entity = ActiveEntity;
            extractSlot.Entity = ActiveEntity;
            pulpSlot.Entity = ActiveEntity;

            progressBar.Progress = ActiveEntity == null ? 0f : ActiveEntity.Progress;

            if (ActiveEntity == null && Main.playerInventory)
                Main.playerInventory = false;
        }

        private sealed class ExtractorPanel : UIElement
        {
            private readonly Asset<Texture2D> texture;

            public ExtractorPanel(Asset<Texture2D> texture)
            {
                this.texture = texture;
            }

            protected override void DrawSelf(SpriteBatch spriteBatch)
            {
                spriteBatch.Draw(texture.Value, GetDimensions().ToRectangle(), Color.White);
            }
        }
    }
}
