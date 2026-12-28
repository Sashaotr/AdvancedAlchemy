using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.UI;
using AdvancedAlchemy.Content.TileEntities;

namespace AdvancedAlchemy.Content.UI
{
    public class ExtractorReservoirVisual : UIElement
    {
        private const int ReservoirWidth = 104;
        private const int ReservoirHeight = 204;

        private const int ReservoirLeft = 68;
        private const int ReservoirTop = 112;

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

            Texture2D glassTexture =
                ExtractorVisualTextureCache.GlassOverlay;

            spriteBatch.Draw(
                workingTexture,
                destination,
                source,
                Color.White
            );

            spriteBatch.Draw(
                glassTexture,
                destination,
                source,
                Color.White
            );
        }
    }
}