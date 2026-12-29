
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.Extractor;
using AdvancedAlchemy.Content.Extractor.Visuals;

namespace AdvancedAlchemy.Content.Extractor.UI
{
    public class ExtractorReservoirVisual : UIElement
    {
        private const int ReservoirWidth = 104;
        private const int ReservoirHeight = 204;

        private const int ReservoirLeft = 68;
        private const int ReservoirTop = 112;

        private const float PrimaryDropEndY = 300f;
        private const float SecondaryDropEndY = 420f;

        private const string BubbleTexturePath =
            "AdvancedAlchemy/Assets/Extractor/UI/bubble";

        public ExtractorTileEntity Entity;

        public ExtractorReservoirVisual()
        {
            Width.Set(520f, 0f);
            Height.Set(520f, 0f);
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            if (Entity == null)
                return;

            Vector2 panelPosition = GetDimensions().Position();

            float level = MathHelper.Clamp(
                Entity.VisualState.LiquidLevel,
                0f,
                1f
            );

            if (level > 0f)
            {
                int visibleHeight = (int)(ReservoirHeight * level);

                if (visibleHeight > 0)
                {
                    int sourceTop = ReservoirHeight - visibleHeight;

                    Rectangle source = new Rectangle(
                        0,
                        sourceTop,
                        ReservoirWidth,
                        visibleHeight
                    );

                    Rectangle destination = new Rectangle(
                        (int)panelPosition.X + ReservoirLeft,
                        (int)panelPosition.Y + ReservoirTop + sourceTop,
                        ReservoirWidth,
                        visibleHeight
                    );

                    Texture2D workingTexture =
                        ExtractorVisualTextureCache.GetWorkingTexture(
                            Entity.VisualState.PrimaryColor,
                            Entity.VisualState.SecondaryColor
                        );

                    spriteBatch.Draw(
                        workingTexture,
                        destination,
                        source,
                        Color.White
                    );
                }
            }

            DrawBubbles(spriteBatch, panelPosition);
            DrawDrops(spriteBatch, panelPosition);
        }

        private void DrawBubbles(
            SpriteBatch spriteBatch,
            Vector2 panelPosition)
        {
            Texture2D bubbleTexture = ModContent.Request<Texture2D>(
                BubbleTexturePath,
                ReLogic.Content.AssetRequestMode.ImmediateLoad
            ).Value;

            foreach (ExtractorBubble bubble in Entity.VisualState.Bubbles)
            {
                float bubbleTop =
                    bubble.Position.Y - bubbleTexture.Height / 2f;

                float bubbleBottom =
                    bubbleTop + bubbleTexture.Height;

                if (bubbleBottom <= 0f)
                    continue;

                int sourceTop = 0;

                if (bubbleTop < 0f)
                    sourceTop = (int)System.Math.Ceiling(-bubbleTop);

                sourceTop = System.Math.Clamp(
                    sourceTop,
                    0,
                    bubbleTexture.Height
                );

                int visibleHeight = bubbleTexture.Height - sourceTop;

                if (visibleHeight <= 0)
                    continue;

                Rectangle source = new Rectangle(
                    0,
                    sourceTop,
                    bubbleTexture.Width,
                    visibleHeight
                );

                Vector2 position = new Vector2(
                    panelPosition.X + ReservoirLeft +
                    bubble.Position.X - bubbleTexture.Width / 2f,

                    panelPosition.Y + ReservoirTop +
                    bubbleTop + sourceTop
                );

                Rectangle destination = new Rectangle(
                    (int)position.X,
                    (int)position.Y,
                    bubbleTexture.Width,
                    visibleHeight
                );

                spriteBatch.Draw(
                    bubbleTexture,
                    destination,
                    source,
                    Color.White * bubble.Alpha
                );
            }
        }

        private void DrawDrops(
            SpriteBatch spriteBatch,
            Vector2 panelPosition)
        {
            foreach (ExtractorDrop drop in Entity.VisualState.Drops)
            {
                Texture2D dropTexture =
                    ExtractorVisualTextureCache.GetDropTexture(
                        drop.BaseColor,
                        drop.IsSecondary
                    );

                float endY = drop.IsSecondary
                    ? SecondaryDropEndY
                    : PrimaryDropEndY;

                int formedHeight = (int)System.Math.Ceiling(
                    dropTexture.Height * drop.FormationProgress
                );

                formedHeight = System.Math.Clamp(
                    formedHeight,
                    0,
                    dropTexture.Height
                );

                if (formedHeight <= 0)
                    continue;

                int sourceTop = dropTexture.Height - formedHeight;

                int sourceBottom = System.Math.Clamp(
                    (int)System.Math.Floor(
                        endY - drop.Position.Y
                    ),
                    0,
                    dropTexture.Height
                );

                int visibleHeight = sourceBottom - sourceTop;

                if (visibleHeight <= 0)
                    continue;

                Rectangle source = new Rectangle(
                    0,
                    sourceTop,
                    dropTexture.Width,
                    visibleHeight
                );

                Vector2 position = new Vector2(
                    panelPosition.X +
                    drop.Position.X -
                    dropTexture.Width / 2f,

                    panelPosition.Y +
                    drop.Position.Y +
                    sourceTop
                );

                Rectangle destination = new Rectangle(
                    (int)position.X,
                    (int)position.Y,
                    dropTexture.Width,
                    visibleHeight
                );

                spriteBatch.Draw(
                    dropTexture,
                    destination,
                    source,
                    Color.White
                );
            }
        }
    }
}
