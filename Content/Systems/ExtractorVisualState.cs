using Microsoft.Xna.Framework;
using Terraria;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.Systems
{
    public sealed class ExtractorVisualState
    {
        public const float TransitionDuration = 1f;

        public float LiquidLevel { get; private set; }

        public int VisualRecipeIndex { get; private set; } = -1;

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

        public void Update(float deltaSeconds, bool isWorking, int activeRecipeIndex)
        {
            deltaSeconds = MathHelper.Clamp(deltaSeconds, 0f, 0.1f);

            int targetRecipeIndex = isWorking ? activeRecipeIndex : -1;

            if (VisualRecipeIndex < 0 && LiquidLevel <= 0f && targetRecipeIndex >= 0)
                VisualRecipeIndex = targetRecipeIndex;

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

                return;
            }

            if (VisualRecipeIndex < 0)
                VisualRecipeIndex = targetRecipeIndex;

            LiquidLevel = MathHelper.Min(
                1f,
                LiquidLevel + deltaSeconds / TransitionDuration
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