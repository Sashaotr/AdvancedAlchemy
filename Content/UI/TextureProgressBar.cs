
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

		public TextureProgressBar(string backgroundTexturePath, string fillTexturePath)
		{
			backgroundTexture = ModContent.Request<Texture2D>(
				backgroundTexturePath,
				AssetRequestMode.ImmediateLoad
			);

			fillTexture = ModContent.Request<Texture2D>(
				fillTexturePath,
				AssetRequestMode.ImmediateLoad
			);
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
			int sourceWidth = (int)(fill.Width * progress);
			int destinationWidth = (int)(destination.Width * progress);

			if (sourceWidth <= 0 || destinationWidth <= 0)
				return;

			// Draw only the left part of the fill texture to reveal the bar progressively.
			Rectangle source = new Rectangle(0, 0, sourceWidth, fill.Height);
			Rectangle fillDestination = new Rectangle(
				destination.X,
				destination.Y,
				destinationWidth,
				destination.Height
			);

			spriteBatch.Draw(fill, fillDestination, source, Color.White);
		}
	}
}
