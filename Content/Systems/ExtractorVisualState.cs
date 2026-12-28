using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.Systems
{
    public sealed class ExtractorVisualState
    {
        public const float TransitionDuration = 1f;

        private const float BubbleMinInterval = 0.6f;
        private const float BubbleMaxInterval = 0.9f;
        private const int BaseBubbleLimit = 10;
        private const float BubbleMinSpeed = 10f;
        private const float BubbleMaxSpeed = 50f;
        private const int ReservoirWidth = 104;
        private const int ReservoirHeight = 204;

        private readonly List<ExtractorBubble> bubbles = new();

        private float bubbleSpawnTimer;

        public float LiquidLevel { get; private set; }

        public int VisualRecipeIndex { get; private set; } = -1;

        public IReadOnlyList<ExtractorBubble> Bubbles => bubbles;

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

                if (LiquidLevel <= 0f ||
                    bubble.Position.Y <= liquidSurface)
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

            int bubbleLimit = (int)MathHelper.Ceiling(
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
            float x = Main.rand.NextFloat(4f, ReservoirWidth - 4f);

            float y = Main.rand.NextFloat(
                ReservoirHeight / 3f,
                ReservoirHeight - 4f
            );

            float speed = Main.rand.NextFloat(
                BubbleMinSpeed,
                BubbleMaxSpeed
            );

            bubbles.Add(
                new ExtractorBubble(
                    new Vector2(x, y),
                    speed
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