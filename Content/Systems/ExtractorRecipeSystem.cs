using System.Collections.Generic;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials;
using AdvancedAlchemy.Content.Items.Materials.Extracts;
using AdvancedAlchemy.Content.Items.Materials.Masses;

namespace AdvancedAlchemy.Content.Systems
{
    public class ExtractorRecipeSystem : ModSystem
    {
        public static IReadOnlyList<ExtractorRecipe> Recipes { get; private set; }

        public override void PostSetupContent()
        {
            Recipes = new List<ExtractorRecipe>
            {
                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<DaybloomMass>(), 1),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<DaybloomExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    }
                )
            };
        }

        public override void Unload()
        {
            Recipes = null;
        }
    }
}
