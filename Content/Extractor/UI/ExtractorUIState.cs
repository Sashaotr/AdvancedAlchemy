using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.Extractor;
using AdvancedAlchemy.Content.UI;

namespace AdvancedAlchemy.Content.Extractor.UI
{
    public class ExtractorUIState : UIState
    {
        public ExtractorTileEntity ActiveEntity;

        private const float FuelSlotLeft = 94f;
        private const float FuelSlotTop = 396f;

        private const float BurnBarLeft = 108f;
        private const float BurnBarTop = 356f;
        private const float BurnBarWidth = 24f;
        private const float BurnBarHeight = 26f;

        private UIElement panel;

        private ExtractorReservoirVisual reservoirVisual;

        private ExtractorItemSlot massSlot;
        private ExtractorItemSlot bottleSlot;
        private ExtractorItemSlot extractSlot;
        private ExtractorItemSlot pulpSlot;
        private ExtractorItemSlot fuelSlot;

        private TextureProgressBar progressBar;
        private TextureProgressBar burnBar;

        public override void OnInitialize()
        {
            Asset<Texture2D> panelTexture = ModContent.Request<Texture2D>(
                "AdvancedAlchemy/Assets/Extractor/UI/ExtractorPanel",
                AssetRequestMode.ImmediateLoad
            );

            panel = new ExtractorPanel(panelTexture);

            panel.Width.Set(520f, 0f);
            panel.Height.Set(520f, 0f);
            panel.HAlign = 0.5f;
            panel.VAlign = 0.5f;
            panel.SetPadding(12f);

            Append(panel);

            reservoirVisual = new ExtractorReservoirVisual();
            reservoirVisual.Left.Set(0f, 0f);
            reservoirVisual.Top.Set(0f, 0f);
            panel.Append(reservoirVisual);

            massSlot = new ExtractorItemSlot(
                0,
                "AdvancedAlchemy/Assets/Extractor/Slots/MassInputSlot",
                false
            );

            massSlot.Left.Set(97f, 0f);
            massSlot.Top.Set(30f, 0f);
            panel.Append(massSlot);

            bottleSlot = new ExtractorItemSlot(
                1,
                "AdvancedAlchemy/Assets/Extractor/Slots/BottleInputSlot",
                false
            );

            bottleSlot.Left.Set(398f, 0f);
            bottleSlot.Top.Set(290f, 0f);
            panel.Append(bottleSlot);

            progressBar = new TextureProgressBar(
                "AdvancedAlchemy/Assets/Extractor/Progress/ExtractorArrowBackground",
                "AdvancedAlchemy/Assets/Extractor/Progress/ExtractorArrowFill"
            );

            progressBar.Width.Set(176f, 0f);
            progressBar.Height.Set(120f, 0f);
            progressBar.Left.Set(200f, 0f);
            progressBar.Top.Set(84f, 0f);
            panel.Append(progressBar);

            burnBar = new TextureProgressBar(
                "AdvancedAlchemy/Assets/Extractor/Progress/ExtractorBurnBackground",
                "AdvancedAlchemy/Assets/Extractor/Progress/ExtractorBurnFill",
                true
            );

            burnBar.Width.Set(BurnBarWidth, 0f);
            burnBar.Height.Set(BurnBarHeight, 0f);
            burnBar.Left.Set(BurnBarLeft, 0f);
            burnBar.Top.Set(BurnBarTop, 0f);
            panel.Append(burnBar);

            extractSlot = new ExtractorItemSlot(
                2,
                "AdvancedAlchemy/Assets/Extractor/Slots/ExtractOutputSlot",
                true
            );

            extractSlot.Left.Set(398f, 0f);
            extractSlot.Top.Set(380f, 0f);
            panel.Append(extractSlot);

            pulpSlot = new ExtractorItemSlot(
                3,
                "AdvancedAlchemy/Assets/Extractor/Slots/GreenPulpOutputSlot",
                true
            );

            pulpSlot.Left.Set(256f, 0f);
            pulpSlot.Top.Set(373f, 0f);
            panel.Append(pulpSlot);

            fuelSlot = new ExtractorItemSlot(
                4,
                "AdvancedAlchemy/Assets/Extractor/Slots/FuelInputSlot",
                false,
                true
            );

            fuelSlot.Left.Set(FuelSlotLeft, 0f);
            fuelSlot.Top.Set(FuelSlotTop, 0f);
            panel.Append(fuelSlot);
        }

        public override void Update(GameTime gameTime)
        {
            base.Update(gameTime);

            reservoirVisual.Entity = ActiveEntity;

            massSlot.Entity = ActiveEntity;
            bottleSlot.Entity = ActiveEntity;
            extractSlot.Entity = ActiveEntity;
            pulpSlot.Entity = ActiveEntity;
            fuelSlot.Entity = ActiveEntity;

            progressBar.Progress =
                ActiveEntity == null ? 0f : ActiveEntity.Progress;

            burnBar.Progress =
                ActiveEntity == null ? 0f : ActiveEntity.BurnProgress;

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
                spriteBatch.Draw(
                    texture.Value,
                    GetDimensions().ToRectangle(),
                    Color.White
                );
            }
        }
    }
}