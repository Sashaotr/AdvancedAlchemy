
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using AdvancedAlchemy.Content.Extractor.Recipes;

namespace AdvancedAlchemy.Content.Extractor.Visuals
{
    public sealed class ExtractorVisualState
    {
        public const float TransitionDuration = 1f;

        private const float BubbleMinInterval = 0.3f;
        private const float BubbleMaxInterval = 0.45f;
        private const int BaseBubbleLimit = 10;

        private const float BubbleMinSpeed = 10f;
        private const float BubbleMaxSpeed = 75f;

        private const float BubbleMinOpacity = 0.25f;
        private const float BubbleMaxOpacity = 0.8f;

        private const float BubbleTopMargin = 4f;
        private const float BubbleBottomMargin = 4f;
        private const float BubbleHalfSize = 4f;

        private const int ReservoirWidth = 104;
        private const int ReservoirHeight = 204;

        private const float PrimaryDropSpawnX = 424f;
        private const float PrimaryDropSpawnY = 234f;

        private const float SecondaryDropSpawnX = 283f;
        private const float SecondaryDropSpawnY = 355f;

        private const float PrimaryDropEndY = 300f;
        private const float SecondaryDropEndY = 420f;

        private const float DropSpeed = 100f;
        private const float DropIntervalVariation = 0.05f;
        private const float DropMinInterval = 0.5f;
        private const float Drop2MinInterval = 1f;

        private readonly List<ExtractorBubble> bubbles = new();
        private readonly List<ExtractorDrop> drops = new();

        private float bubbleSpawnTimer;
        private float dropSpawnTimer;
        private float drop2SpawnTimer;

        public float LiquidLevel { get; private set; }

        public int VisualRecipeIndex { get; private set; } = -1;

        public IReadOnlyList<ExtractorBubble> Bubbles => bubbles;

        public IReadOnlyList<ExtractorDrop> Drops => drops;

        public Color PrimaryColor
        {
            get
            {
                ExtractorRecipe recipe = GetVisualRecipe();
                return recipe?.PrimaryColor ?? new Color(255, 255, 0);
            }
        }

        public Color SecondaryColor
        {
            get
            {
                ExtractorRecipe recipe = GetVisualRecipe();
                return recipe?.SecondaryColor ?? new Color(0, 255, 0);
            }
        }

        public void Update(
            float deltaSeconds,
            bool isWorking,
            int activeRecipeIndex,
            float fuelSpeedMultiplier)
        {
            deltaSeconds = MathHelper.Clamp(deltaSeconds, 0f, 0.1f);

            int targetRecipeIndex = isWorking ? activeRecipeIndex : -1;

            if (VisualRecipeIndex < 0 &&
                LiquidLevel <= 0f &&
                targetRecipeIndex >= 0)
            {
                VisualRecipeIndex = targetRecipeIndex;
            }

            bool recipeChanged =
                targetRecipeIndex >= 0 &&
                VisualRecipeIndex >= 0 &&
                targetRecipeIndex != VisualRecipeIndex;

            if (targetRecipeIndex < 0 || recipeChanged)
            {
                LiquidLevel = MathHelper.Max(
                    0f,
                    LiquidLevel - deltaSeconds / TransitionDuration
                );

                if (LiquidLevel <= 0f)
                    VisualRecipeIndex = targetRecipeIndex;
            }
            else
            {
                if (VisualRecipeIndex < 0)
                    VisualRecipeIndex = targetRecipeIndex;

                LiquidLevel = MathHelper.Min(
                    1f,
                    LiquidLevel + deltaSeconds / TransitionDuration
                );
            }

            UpdateBubbles(
                deltaSeconds,
                isWorking,
                fuelSpeedMultiplier
            );

            UpdateDrops(
                deltaSeconds,
                isWorking,
                fuelSpeedMultiplier
            );
        }

        private void UpdateBubbles(
            float deltaSeconds,
            bool isWorking,
            float fuelSpeedMultiplier)
        {
            float liquidSurface = ReservoirHeight * (1f - LiquidLevel);

            for (int i = bubbles.Count - 1; i >= 0; i--)
            {
                ExtractorBubble bubble = bubbles[i];

                bubble.Update(deltaSeconds);

                bool reachedLiquidSurface =
                    bubble.Position.Y <= liquidSurface;

                bool leftReservoir =
                    bubble.Position.Y + BubbleHalfSize <= 0f;

                if (LiquidLevel <= 0f ||
                    reachedLiquidSurface ||
                    leftReservoir)
                {
                    bubbles.RemoveAt(i);
                }
            }

            if (!isWorking || LiquidLevel < 1f)
            {
                bubbleSpawnTimer = 0f;
                return;
            }

            fuelSpeedMultiplier = MathHelper.Max(
                1f,
                fuelSpeedMultiplier
            );

            int bubbleLimit = (int)System.Math.Ceiling(
                BaseBubbleLimit * fuelSpeedMultiplier
            );

            if (bubbles.Count >= bubbleLimit)
            {
                bubbleSpawnTimer = 0f;
                return;
            }

            bubbleSpawnTimer -= deltaSeconds;

            if (bubbleSpawnTimer > 0f)
                return;

            SpawnBubble();

            float interval = Main.rand.NextFloat(
                BubbleMinInterval,
                BubbleMaxInterval
            );

            bubbleSpawnTimer = interval / fuelSpeedMultiplier;
        }

        private void SpawnBubble()
        {
            float x = Main.rand.NextFloat(
                BubbleTopMargin,
                ReservoirWidth - BubbleBottomMargin
            );

            float randomValue = Main.rand.NextFloat();

            float normalizedHeight = (
                (float)System.Math.Sqrt(
                    1f + 5.25f * randomValue
                ) - 1f
            ) / 1.5f;

            float minY = ReservoirHeight / 3f;
            float maxY = ReservoirHeight - BubbleBottomMargin;

            float y = MathHelper.Lerp(
                minY,
                maxY,
                normalizedHeight
            );

            float speed = MathHelper.Lerp(
                BubbleMinSpeed,
                BubbleMaxSpeed,
                normalizedHeight
            );

            float opacity = Main.rand.NextFloat(
                BubbleMinOpacity,
                BubbleMaxOpacity
            );

            bubbles.Add(
                new ExtractorBubble(
                    new Vector2(x, y),
                    speed,
                    opacity
                )
            );
        }

        private void UpdateDrops(
            float deltaSeconds,
            bool isWorking,
            float fuelSpeedMultiplier)
        {
            for (int i = drops.Count - 1; i >= 0; i--)
            {
                ExtractorDrop drop = drops[i];

                drop.Update(deltaSeconds);

                float endY = drop.IsSecondary
                    ? SecondaryDropEndY
                    : PrimaryDropEndY;

                if (drop.Position.Y >= endY)
                    drops.RemoveAt(i);
            }

            if (!isWorking)
            {
                dropSpawnTimer = 0f;
                drop2SpawnTimer = 0f;
                return;
            }

            fuelSpeedMultiplier = MathHelper.Max(
                1f,
                fuelSpeedMultiplier
            );

            dropSpawnTimer -= deltaSeconds;
            drop2SpawnTimer -= deltaSeconds;

            if (dropSpawnTimer <= 0f)
            {
                SpawnDrop(false);

                float interval = Main.rand.NextFloat(
                    DropMinInterval - DropIntervalVariation,
                    DropMinInterval + DropIntervalVariation
                );

                dropSpawnTimer = interval / fuelSpeedMultiplier;
            }

            if (drop2SpawnTimer <= 0f)
            {
                SpawnDrop(true);

                float interval = Main.rand.NextFloat(
                    Drop2MinInterval - DropIntervalVariation,
                    Drop2MinInterval + DropIntervalVariation
                );

                drop2SpawnTimer = interval / fuelSpeedMultiplier;
            }
        }

        private void SpawnDrop(bool isSecondary)
        {
            Color color = isSecondary
                ? SecondaryColor
                : PrimaryColor;

            float spawnX = isSecondary
                ? SecondaryDropSpawnX
                : PrimaryDropSpawnX;

            float spawnY = isSecondary
                ? SecondaryDropSpawnY
                : PrimaryDropSpawnY;

            drops.Add(
                new ExtractorDrop(
                    new Vector2(spawnX, spawnY),
                    DropSpeed,
                    color,
                    isSecondary
                )
            );
        }

        private ExtractorRecipe GetVisualRecipe()
        {
            if (VisualRecipeIndex < 0)
                return null;

            var recipes = ExtractorRecipeSystem.Recipes;

            if (recipes == null || VisualRecipeIndex >= recipes.Count)
                return null;

            return recipes[VisualRecipeIndex];
        }
    }
}
