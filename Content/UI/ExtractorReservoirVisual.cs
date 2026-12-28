
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorReservoirVisual : UIElement
    {
        private const int ReservoirWidth = 104;
        private const int ReservoirHeight = 204;

        private const int ReservoirLeft = 68;
        private const int ReservoirTop = 112;

        private const string BubbleTexturePath =
            "AdvancedAlchemy/Assets/UI/Extractor/bubble";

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

            float level = MathHelper.Clamp(
                Entity.VisualState.LiquidLevel,
                0f,
                1f
            );

            if (level <= 0f)
                return;

            int visibleHeight = (int)(ReservoirHeight * level);

            if (visibleHeight <= 0)
                return;

            int sourceTop = ReservoirHeight - visibleHeight;

            Rectangle source = new Rectangle(
                0,
                sourceTop,
                ReservoirWidth,
                visibleHeight
            );

            Vector2 panelPosition = GetDimensions().Position();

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

            DrawBubbles(spriteBatch, panelPosition);
        }

        private void DrawBubbles(
            SpriteBatch spriteBatch,
            Vector2 panelPosition)
        {
            Texture2D bubbleTexture = ModContent.Request<Texture2D>(
                BubbleTexturePath,
                AssetRequestMode.ImmediateLoad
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
                {
                    sourceTop = (int)System.Math.Ceiling(-bubbleTop);
                }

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
    }
}
