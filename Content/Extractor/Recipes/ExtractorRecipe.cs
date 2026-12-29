using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;

namespace AdvancedAlchemy.Content.Extractor.Recipes
{
    public sealed class ExtractorIngredient
    {
        public int Slot { get; }
        public int ItemType { get; }
        public int Stack { get; }

        public ExtractorIngredient(int slot, int itemType, int stack)
        {
            if (slot < 0 || slot > 1)
                throw new ArgumentOutOfRangeException(nameof(slot));

            if (itemType <= 0)
                throw new ArgumentOutOfRangeException(nameof(itemType));

            if (stack <= 0)
                throw new ArgumentOutOfRangeException(nameof(stack));

            Slot = slot;
            ItemType = itemType;
            Stack = stack;
        }
    }

    public sealed class ExtractorProduct
    {
        public int Slot { get; }
        public int ItemType { get; }
        public int Stack { get; }

        public ExtractorProduct(int slot, int itemType, int stack)
        {
            if (slot < 2 || slot > 3)
                throw new ArgumentOutOfRangeException(nameof(slot));

            if (itemType <= 0)
                throw new ArgumentOutOfRangeException(nameof(itemType));

            if (stack <= 0)
                throw new ArgumentOutOfRangeException(nameof(stack));

            Slot = slot;
            ItemType = itemType;
            Stack = stack;
        }
    }

    public sealed class ExtractorRecipe
    {
        public int Time { get; }
        public IReadOnlyList<ExtractorIngredient> Ingredients { get; }
        public IReadOnlyList<ExtractorProduct> Products { get; }
        public Color PrimaryColor { get; }
        public Color SecondaryColor { get; }

        public ExtractorRecipe(
            int time,
            IReadOnlyList<ExtractorIngredient> ingredients,
            IReadOnlyList<ExtractorProduct> products,
            Color? primaryColor = null,
            Color? secondaryColor = null)
        {
            if (time <= 0)
                throw new ArgumentOutOfRangeException(nameof(time));

            if (ingredients == null || ingredients.Count == 0)
                throw new ArgumentException("Recipe must have at least one ingredient.", nameof(ingredients));

            if (products == null || products.Count == 0)
                throw new ArgumentException("Recipe must have at least one product.", nameof(products));

            var usedInputSlots = new HashSet<int>();

            foreach (ExtractorIngredient ingredient in ingredients)
            {
                if (!usedInputSlots.Add(ingredient.Slot))
                    throw new ArgumentException("An input slot cannot be used more than once.", nameof(ingredients));
            }

            var usedOutputSlots = new HashSet<int>();

            foreach (ExtractorProduct product in products)
            {
                if (!usedOutputSlots.Add(product.Slot))
                    throw new ArgumentException("An output slot cannot be used more than once.", nameof(products));
            }

            Time = time;
            Ingredients = ingredients;
            Products = products;
            PrimaryColor = primaryColor ?? new Color(255, 255, 0);
            SecondaryColor = secondaryColor ?? new Color(0, 255, 0);
        }

        public bool MatchesInputs(Item[] slots)
        {
            bool[] usedSlots = new bool[2];

            foreach (ExtractorIngredient ingredient in Ingredients)
            {
                Item item = slots[ingredient.Slot];

                if (item == null || item.IsAir)
                    return false;

                if (item.type != ingredient.ItemType || item.stack < ingredient.Stack)
                    return false;

                usedSlots[ingredient.Slot] = true;
            }

            for (int i = 0; i < 2; i++)
            {
                if (!usedSlots[i] && slots[i] != null && !slots[i].IsAir)
                    return false;
            }

            return true;
        }

        public bool CanAcceptProducts(Item[] slots)
        {
            foreach (ExtractorProduct product in Products)
            {
                Item item = slots[product.Slot];

                if (item == null || item.IsAir)
                {
                    Item sample = new Item();
                    sample.SetDefaults(product.ItemType);

                    if (product.Stack > sample.maxStack)
                        return false;

                    continue;
                }

                if (item.type != product.ItemType)
                    return false;

                if (item.stack + product.Stack > item.maxStack)
                    return false;
            }

            return true;
        }

        public void ConsumeIngredients(Item[] slots)
        {
            foreach (ExtractorIngredient ingredient in Ingredients)
            {
                Item item = slots[ingredient.Slot];
                item.stack -= ingredient.Stack;

                if (item.stack <= 0)
                    item.TurnToAir();
            }
        }

        public void CreateProducts(Item[] slots)
        {
            foreach (ExtractorProduct product in Products)
            {
                Item item = slots[product.Slot];

                if (item == null || item.IsAir)
                {
                    item = new Item();
                    item.SetDefaults(product.ItemType);
                    item.stack = product.Stack;
                    slots[product.Slot] = item;
                }
                else
                {
                    item.stack += product.Stack;
                }
            }
        }
    }
}