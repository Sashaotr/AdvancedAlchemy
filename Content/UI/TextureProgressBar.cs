using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.ModLoader;
using Terraria.UI;

namespace AdvancedAlchemy.Content.UI
{
    public class TextureProgressBar : UIElement
    {
        private readonly Asset<Texture2D> backgroundTexture;
        private readonly Asset<Texture2D> fillTexture;

        public float Progress { get; set; }

        public bool Vertical { get; set; }

        public TextureProgressBar(
            string backgroundTexturePath,
            string fillTexturePath,
            bool vertical = false)
        {
            backgroundTexture = ModContent.Request<Texture2D>(
                backgroundTexturePath,
                AssetRequestMode.ImmediateLoad
            );

            fillTexture = ModContent.Request<Texture2D>(
                fillTexturePath,
                AssetRequestMode.ImmediateLoad
            );

            Vertical = vertical;
        }

        protected override void DrawSelf(SpriteBatch spriteBatch)
        {
            Rectangle destination = GetDimensions().ToRectangle();
            Texture2D background = backgroundTexture.Value;

            spriteBatch.Draw(background, destination, Color.White);

            float progress = MathHelper.Clamp(Progress, 0f, 1f);

            if (progress <= 0f)
                return;

            Texture2D fill = fillTexture.Value;

            if (Vertical)
                DrawVerticalFill(spriteBatch, fill, destination, progress);
            else
                DrawHorizontalFill(spriteBatch, fill, destination, progress);
        }

        private static void DrawHorizontalFill(
            SpriteBatch spriteBatch,
            Texture2D fill,
            Rectangle destination,
            float progress)
        {
            int sourceWidth = (int)(fill.Width * progress);
            int destinationWidth = (int)(destination.Width * progress);

            if (sourceWidth <= 0 || destinationWidth <= 0)
                return;

            Rectangle source = new Rectangle(
                0,
                0,
                sourceWidth,
                fill.Height
            );

            Rectangle fillDestination = new Rectangle(
                destination.X,
                destination.Y,
                destinationWidth,
                destination.Height
            );

            spriteBatch.Draw(
                fill,
                fillDestination,
                source,
                Color.White
            );
        }

        private static void DrawVerticalFill(
            SpriteBatch spriteBatch,
            Texture2D fill,
            Rectangle destination,
            float progress)
        {
            int sourceHeight = (int)(fill.Height * progress);
            int destinationHeight = (int)(destination.Height * progress);

            if (sourceHeight <= 0 || destinationHeight <= 0)
                return;

            Rectangle source = new Rectangle(
                0,
                fill.Height - sourceHeight,
                fill.Width,
                sourceHeight
            );

            Rectangle fillDestination = new Rectangle(
                destination.X,
                destination.Bottom - destinationHeight,
                destination.Width,
                destinationHeight
            );

            spriteBatch.Draw(
                fill,
                fillDestination,
                source,
                Color.White
            );
        }
    }
}