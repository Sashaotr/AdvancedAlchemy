
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Items.Materials;
using AdvancedAlchemy.Content.Items.Materials.Extracts;
using AdvancedAlchemy.Content.Items.Materials.Masses;

namespace AdvancedAlchemy.Content.Extractor.Recipes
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
                        new ExtractorIngredient(0, ModContent.ItemType<BlinkrootMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<BlinkrootExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(254, 193, 2),
                    new Color(61, 133, 52)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<DaybloomMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<DaybloomExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(255, 215, 0),
                    new Color(0, 185, 0)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<DeathweedMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<DeathweedExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(181,70,144),
                    new Color(35, 95, 15)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<FireblossomMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<FireblossomExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(254, 85, 2),
                    new Color(35, 95, 15)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<MoonglowMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<MoonglowExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(79, 163, 241),
                    new Color(40, 101, 13)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<ShiverthornMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<ShiverthornExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(128, 180, 226),
                    new Color(0, 185, 0)
                ),

                new ExtractorRecipe(
                    120,
                    new ExtractorIngredient[]
                    {
                        new ExtractorIngredient(0, ModContent.ItemType<WaterleafMass>(), 5),
                        new ExtractorIngredient(1, ItemID.Bottle, 1)
                    },
                    new ExtractorProduct[]
                    {
                        new ExtractorProduct(2, ModContent.ItemType<WaterleafExtract>(), 1),
                        new ExtractorProduct(3, ModContent.ItemType<GreenPulp>(), 1)
                    },
                    new Color(78, 224, 197),
                    new Color(66, 109, 8)
                )
            };
        }

        public override void Unload()
        {
            Recipes = null;
        }
    }
}
