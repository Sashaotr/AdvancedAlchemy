
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.ModLoader;

namespace AdvancedAlchemy.Content.UI
{
    public static class ExtractorVisualTextureCache
    {
        private static readonly Dictionary<(uint Primary, uint Secondary), Texture2D> WorkingTextures = new();
        private static readonly List<Texture2D> PendingDisposal = new();

        private const string WorkingOverlayPath =
            "AdvancedAlchemy/Assets/UI/Extractor/ExtractorWorkingOverlay";

        private const string GlassOverlayPath =
            "AdvancedAlchemy/Assets/UI/Extractor/ExtractorGlassOverlay";

        public static Texture2D GlassOverlay
        {
            get
            {
                DisposePendingTextures();

                return ModContent.Request<Texture2D>(
                    GlassOverlayPath,
                    AssetRequestMode.ImmediateLoad
                ).Value;
            }
        }

        public static Texture2D GetWorkingTexture(Color primary, Color secondary)
        {
            DisposePendingTextures();

            var key = (primary.PackedValue, secondary.PackedValue);

            if (WorkingTextures.TryGetValue(key, out Texture2D cached))
                return cached;

            Texture2D source = ModContent.Request<Texture2D>(
                WorkingOverlayPath,
                AssetRequestMode.ImmediateLoad
            ).Value;

            Color[] sourcePixels = new Color[source.Width * source.Height];
            Color[] resultPixels = new Color[sourcePixels.Length];

            source.GetData(sourcePixels);

            for (int i = 0; i < sourcePixels.Length; i++)
            {
                Color pixel = sourcePixels[i];

                float luminance = (
                    pixel.R * 0.2126f +
                    pixel.G * 0.7152f +
                    pixel.B * 0.0722f
                ) / 255f;

                Color result = Color.Lerp(
                    secondary,
                    primary,
                    MathHelper.Clamp(luminance, 0f, 1f)
                );

                result.A = pixel.A;
                resultPixels[i] = result;
            }

            Texture2D texture = new Texture2D(
                Main.graphics.GraphicsDevice,
                source.Width,
                source.Height
            );

            texture.SetData(resultPixels);
            WorkingTextures.Add(key, texture);

            return texture;
        }

        public static void Unload()
        {
            foreach (Texture2D texture in WorkingTextures.Values)
            {
                if (texture != null)
                    PendingDisposal.Add(texture);
            }

            WorkingTextures.Clear();
        }

        private static void DisposePendingTextures()
        {
            foreach (Texture2D texture in PendingDisposal)
                texture?.Dispose();

            PendingDisposal.Clear();
        }
    }
}
