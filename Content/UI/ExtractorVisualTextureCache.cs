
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

        public static Texture2D GetWorkingTexture(Color primary, Color secondary)
        {
            DisposePendingTextures();

            var key = (primary.PackedValue, secondary.PackedValue);

            if (WorkingTextures.TryGetValue(key, out Texture2D cached))
                return cached;

            Texture2D workingSource = ModContent.Request<Texture2D>(
                WorkingOverlayPath,
                AssetRequestMode.ImmediateLoad
            ).Value;

            Texture2D glassSource = ModContent.Request<Texture2D>(
                GlassOverlayPath,
                AssetRequestMode.ImmediateLoad
            ).Value;

            Color[] workingPixels = new Color[
                workingSource.Width * workingSource.Height
            ];

            Color[] glassPixels = new Color[
                glassSource.Width * glassSource.Height
            ];

            if (workingSource.Width != glassSource.Width ||
                workingSource.Height != glassSource.Height)
            {
                throw new System.InvalidOperationException(
                    "ExtractorWorkingOverlay and ExtractorGlassOverlay must have identical dimensions."
                );
            }

            workingSource.GetData(workingPixels);
            glassSource.GetData(glassPixels);

            Color[] resultPixels = new Color[workingPixels.Length];

            for (int i = 0; i < workingPixels.Length; i++)
            {
                Color workingPixel = workingPixels[i];
                Color glassPixel = glassPixels[i];

                float transition = (
                    workingPixel.R * 0.2126f +
                    workingPixel.G * 0.7152f +
                    workingPixel.B * 0.0722f
                ) / 255f;

                Color liquidColor = Color.Lerp(
                    secondary,
                    primary,
                    MathHelper.Clamp(transition, 0f, 1f)
                );

                float glassBrightness = (
                    glassPixel.R * 0.2126f +
                    glassPixel.G * 0.7152f +
                    glassPixel.B * 0.0722f
                ) / 255f;

                glassBrightness = MathHelper.Clamp(
                    glassBrightness,
                    0f,
                    1f
                );

                resultPixels[i] = new Color(
                    (byte)(liquidColor.R * glassBrightness),
                    (byte)(liquidColor.G * glassBrightness),
                    (byte)(liquidColor.B * glassBrightness),
                    workingPixel.A
                );
            }

            Texture2D texture = new Texture2D(
                Main.graphics.GraphicsDevice,
                workingSource.Width,
                workingSource.Height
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
