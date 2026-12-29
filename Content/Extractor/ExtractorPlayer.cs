using System.Collections.Generic;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;
using AdvancedAlchemy.Content.Extractor.Recipes;
using AdvancedAlchemy.Content.Extractor.UI;

namespace AdvancedAlchemy.Content.Extractor
{
    public class ExtractorPlayer : ModPlayer
    {
        public override bool ShiftClickSlot(Item[] inventory, int context, int slot)
        {
            if (!ReferenceEquals(inventory, Player.inventory))
                return false;

            if (ExtractorUISystem.Interface?.CurrentState != ExtractorUISystem.UIState)
                return false;

            if (slot < 0 || slot >= inventory.Length)
                return true;

            ExtractorTileEntity entity = ExtractorUISystem.UIState?.ActiveEntity;

            if (entity == null || entity.slots == null || entity.slots.Length < 5)
                return true;

            Item source = inventory[slot];

            if (source == null || source.IsAir)
                return true;

            bool inserted;

            if (ExtractorFuel.IsFuel(source.type))
                inserted = TryInsertFuel(source, entity);
            else
                inserted = TryInsertIntoInputSlot(source, entity);

            if (inserted)
                SoundEngine.PlaySound(SoundID.Grab);

            if (source.stack <= 0)
                source.TurnToAir();

            return true;
        }

        private static bool TryInsertFuel(
            Item source,
            ExtractorTileEntity entity)
        {
            Item destination = entity.slots[4];

            if (destination == null)
            {
                destination = new Item();
                entity.slots[4] = destination;
            }

            if (destination.IsAir)
            {
                entity.slots[4] = source.Clone();
                source.TurnToAir();
                return true;
            }

            if (destination.type != source.type ||
                destination.stack >= destination.maxStack)
            {
                return false;
            }

            if (!ItemLoader.TryStackItems(destination, source, out int transferred))
                return false;

            return transferred > 0;
        }

        private static bool TryInsertIntoInputSlot(
            Item source,
            ExtractorTileEntity entity)
        {
            IReadOnlyList<ExtractorRecipe> recipes = ExtractorRecipeSystem.Recipes;

            if (recipes == null || recipes.Count == 0)
                return false;

            List<int> matchingSlots = new List<int>();

            foreach (ExtractorRecipe recipe in recipes)
            {
                foreach (ExtractorIngredient ingredient in recipe.Ingredients)
                {
                    if (ingredient.ItemType != source.type ||
                        matchingSlots.Contains(ingredient.Slot))
                    {
                        continue;
                    }

                    matchingSlots.Add(ingredient.Slot);
                }
            }

            foreach (int slotIndex in matchingSlots)
            {
                if (slotIndex < 0 || slotIndex > 1 ||
                    slotIndex >= entity.slots.Length)
                {
                    continue;
                }

                if (entity.slots[slotIndex] == null)
                    entity.slots[slotIndex] = new Item();

                Item destination = entity.slots[slotIndex];

                if (destination.IsAir)
                {
                    entity.slots[slotIndex] = source.Clone();
                    source.TurnToAir();
                    return true;
                }

                if (destination.type != source.type ||
                    destination.stack >= destination.maxStack)
                {
                    continue;
                }

                if (ItemLoader.TryStackItems(
                    destination,
                    source,
                    out int transferred) && transferred > 0)
                {
                    if (source.stack <= 0)
                        source.TurnToAir();

                    return true;
                }
            }

            return false;
        }
    }
}