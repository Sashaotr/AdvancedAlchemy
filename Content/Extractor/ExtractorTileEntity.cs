using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using AdvancedAlchemy.Content.Extractor.Recipes;
using AdvancedAlchemy.Content.Extractor.Visuals;

namespace AdvancedAlchemy.Content.Extractor
{
    public class ExtractorTileEntity : ModTileEntity
    {
        public Item[] slots = new Item[5];

        public ExtractorVisualState VisualState { get; } = new ExtractorVisualState();

        private float timer;
        private int activeRecipeIndex = -1;
        private bool completedThisTick;
        private float completedRecipeTime;

        private int fuelBurnTimeRemaining;
        private int fuelBurnTimeTotal;
        private float fuelSpeedMultiplier;

        public bool IsBurning => fuelBurnTimeRemaining > 0;

        public int ActiveRecipeIndex => activeRecipeIndex;

        public float FuelSpeedMultiplier =>
            IsBurning ? fuelSpeedMultiplier : 1f;

        public bool IsWorking
        {
            get
            {
                if (!IsBurning || activeRecipeIndex < 0)
                    return false;

                if (!TryFindMatchingRecipe(
                    out int matchingIndex,
                    out ExtractorRecipe matchingRecipe))
                {
                    return false;
                }

                return matchingIndex == activeRecipeIndex &&
                       matchingRecipe.CanAcceptProducts(slots);
            }
        }

        public float BurnProgress
        {
            get
            {
                if (!IsBurning || fuelBurnTimeTotal <= 0)
                    return 0f;

                return MathHelper.Clamp(
                    fuelBurnTimeRemaining / (float)fuelBurnTimeTotal,
                    0f,
                    1f
                );
            }
        }

        public float CurrentProgressTicks =>
            completedThisTick ? completedRecipeTime : timer;

        public float RequiredProgressTicks
        {
            get
            {
                if (completedThisTick)
                    return completedRecipeTime;

                if (!TryFindMatchingRecipe(
                    out int matchingIndex,
                    out ExtractorRecipe matchingRecipe))
                {
                    return 0f;
                }

                if (matchingIndex != activeRecipeIndex ||
                    !matchingRecipe.CanAcceptProducts(slots))
                {
                    return 0f;
                }

                return matchingRecipe.Time;
            }
        }

        public float Progress
        {
            get
            {
                float requiredTicks = RequiredProgressTicks;

                if (requiredTicks <= 0f)
                    return 0f;

                return MathHelper.Clamp(
                    CurrentProgressTicks / requiredTicks,
                    0f,
                    1f
                );
            }
        }

        public ExtractorTileEntity()
        {
            InitializeSlots();
        }

        private void InitializeSlots()
        {
            if (slots == null)
            {
                slots = new Item[5];
            }
            else if (slots.Length != 5)
            {
                Item[] oldSlots = slots;
                slots = new Item[5];

                for (int i = 0; i < oldSlots.Length && i < slots.Length; i++)
                    slots[i] = oldSlots[i];
            }

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                    slots[i] = new Item();
            }
        }

        private bool TryFindMatchingRecipe(
            out int matchingIndex,
            out ExtractorRecipe matchingRecipe)
        {
            matchingIndex = -1;
            matchingRecipe = null;

            IReadOnlyList<ExtractorRecipe> recipes = ExtractorRecipeSystem.Recipes;

            if (recipes == null || recipes.Count == 0)
                return false;

            for (int i = 0; i < recipes.Count; i++)
            {
                if (!recipes[i].MatchesInputs(slots))
                    continue;

                matchingIndex = i;
                matchingRecipe = recipes[i];
                return true;
            }

            return false;
        }

        public override void Update()
        {
            InitializeSlots();

            completedThisTick = false;
            completedRecipeTime = 0f;

            UpdateFuelBurning();

            if (!TryFindMatchingRecipe(
                out int matchingIndex,
                out ExtractorRecipe matchingRecipe))
            {
                ResetProgress();
                UpdateVisualState();
                return;
            }

            if (!matchingRecipe.CanAcceptProducts(slots))
            {
                ResetProgress();
                UpdateVisualState();
                return;
            }

            if (activeRecipeIndex != matchingIndex)
                timer = 0f;

            activeRecipeIndex = matchingIndex;

            if (!IsBurning)
            {
                TryIgniteFuel();
                UpdateVisualState();
                return;
            }

            timer += fuelSpeedMultiplier;

            if (timer >= matchingRecipe.Time)
            {
                matchingRecipe.ConsumeIngredients(slots);
                matchingRecipe.CreateProducts(slots);

                timer = 0f;
                activeRecipeIndex = matchingIndex;

                completedThisTick = true;
                completedRecipeTime = matchingRecipe.Time;
            }

            UpdateVisualState();
        }

        private void UpdateVisualState()
        {
            if (Main.dedServ)
                return;

            VisualState.Update(
                1f / 60f,
                IsWorking,
                activeRecipeIndex,
                FuelSpeedMultiplier
            );
        }

        private void UpdateFuelBurning()
        {
            if (!IsBurning)
                return;

            fuelBurnTimeRemaining--;

            if (fuelBurnTimeRemaining > 0)
                return;

            fuelBurnTimeRemaining = 0;
            fuelBurnTimeTotal = 0;
            fuelSpeedMultiplier = 0f;
        }

        private bool TryIgniteFuel()
        {
            Item fuel = slots[4];

            if (fuel == null || fuel.IsAir)
                return false;

            if (!ExtractorFuel.TryGetFuelData(
                fuel.type,
                out int burnTime,
                out float speedMultiplier))
            {
                return false;
            }

            fuel.stack--;

            if (fuel.stack <= 0)
                fuel.TurnToAir();

            fuelBurnTimeRemaining = burnTime;
            fuelBurnTimeTotal = burnTime;
            fuelSpeedMultiplier = speedMultiplier;

            return true;
        }

        private void ResetProgress()
        {
            timer = 0f;
            activeRecipeIndex = -1;
            completedThisTick = false;
            completedRecipeTime = 0f;
        }

        public override void SaveData(TagCompound tag)
        {
            InitializeSlots();

            for (int i = 0; i < slots.Length; i++)
                tag[$"slot{i}"] = slots[i];

            tag["recipeProgress"] = timer;
            tag["activeRecipeIndex"] = activeRecipeIndex;

            tag["fuelBurnTimeRemaining"] = fuelBurnTimeRemaining;
            tag["fuelBurnTimeTotal"] = fuelBurnTimeTotal;
            tag["fuelSpeedMultiplier"] = fuelSpeedMultiplier;
        }

        public override void LoadData(TagCompound tag)
        {
            slots = new Item[5];

            for (int i = 0; i < slots.Length; i++)
                slots[i] = new Item();

            if (tag.ContainsKey("slot0"))
            {
                for (int i = 0; i < slots.Length; i++)
                {
                    if (tag.ContainsKey($"slot{i}"))
                        slots[i] = tag.Get<Item>($"slot{i}") ?? new Item();
                }
            }
            else
            {
                if (tag.ContainsKey("massSlot"))
                    slots[0] = tag.Get<Item>("massSlot") ?? new Item();

                if (tag.ContainsKey("extractSlot"))
                    slots[2] = tag.Get<Item>("extractSlot") ?? new Item();
            }

            timer = tag.ContainsKey("recipeProgress")
                ? tag.GetFloat("recipeProgress")
                : tag.GetInt("timer");

            activeRecipeIndex = tag.ContainsKey("activeRecipeIndex")
                ? tag.GetInt("activeRecipeIndex")
                : -1;

            fuelBurnTimeRemaining = tag.GetInt("fuelBurnTimeRemaining");
            fuelBurnTimeTotal = tag.GetInt("fuelBurnTimeTotal");
            fuelSpeedMultiplier = tag.GetFloat("fuelSpeedMultiplier");

            if (fuelBurnTimeRemaining <= 0 || fuelBurnTimeTotal <= 0)
            {
                fuelBurnTimeRemaining = 0;
                fuelBurnTimeTotal = 0;
                fuelSpeedMultiplier = 0f;
            }

            completedThisTick = false;
            completedRecipeTime = 0f;

            InitializeSlots();
        }

        public override void NetSend(BinaryWriter writer)
        {
            InitializeSlots();

            for (int i = 0; i < slots.Length; i++)
                ItemIO.Send(slots[i], writer, writeStack: true);

            writer.Write(timer);
            writer.Write(activeRecipeIndex);

            writer.Write(fuelBurnTimeRemaining);
            writer.Write(fuelBurnTimeTotal);
            writer.Write(fuelSpeedMultiplier);
        }

        public override void NetReceive(BinaryReader reader)
        {
            slots = new Item[5];

            for (int i = 0; i < slots.Length; i++)
                slots[i] = ItemIO.Receive(reader, readStack: true);

            timer = reader.ReadSingle();
            activeRecipeIndex = reader.ReadInt32();

            fuelBurnTimeRemaining = reader.ReadInt32();
            fuelBurnTimeTotal = reader.ReadInt32();
            fuelSpeedMultiplier = reader.ReadSingle();

            completedThisTick = false;
            completedRecipeTime = 0f;

            InitializeSlots();
        }

        public override bool IsTileValidForEntity(int x, int y)
        {
            Tile tile = Main.tile[x, y];

            return tile.HasTile &&
                   tile.TileType == ModContent.TileType<ExtractorTile>();
        }
    }
}