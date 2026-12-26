using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using AdvancedAlchemy.Content.Systems;

namespace AdvancedAlchemy.Content.TileEntities
{
    public class ExtractorTileEntity : ModTileEntity
    {
        public Item[] slots = new Item[4];

        private int timer;
        private int activeRecipeIndex = -1;
        private bool completedThisTick;
        private int completedRecipeTime;

        public int CurrentProgressTicks => completedThisTick ? completedRecipeTime : timer;

        public int RequiredProgressTicks
        {
            get
            {
                if (completedThisTick)
                    return completedRecipeTime;

                if (!TryFindMatchingRecipe(out int matchingIndex, out ExtractorRecipe matchingRecipe))
                    return 0;

                if (matchingIndex != activeRecipeIndex || !matchingRecipe.CanAcceptProducts(slots))
                    return 0;

                return matchingRecipe.Time;
            }
        }

        public float Progress
        {
            get
            {
                int requiredTicks = RequiredProgressTicks;
                if (requiredTicks <= 0)
                    return 0f;

                return MathHelper.Clamp(CurrentProgressTicks / (float)requiredTicks, 0f, 1f);
            }
        }

        public ExtractorTileEntity()
        {
            InitializeSlots();
        }

        private void InitializeSlots()
        {
            if (slots == null || slots.Length != 4)
                slots = new Item[4];

            for (int i = 0; i < slots.Length; i++)
            {
                if (slots[i] == null)
                    slots[i] = new Item();
            }
        }

        private bool TryFindMatchingRecipe(out int matchingIndex, out ExtractorRecipe matchingRecipe)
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
            completedRecipeTime = 0;

            if (!TryFindMatchingRecipe(out int matchingIndex, out ExtractorRecipe matchingRecipe))
            {
                ResetProgress();
                return;
            }

            if (!matchingRecipe.CanAcceptProducts(slots))
            {
                ResetProgress();
                return;
            }

            if (activeRecipeIndex != matchingIndex)
                timer = 0;

            activeRecipeIndex = matchingIndex;
            timer++;

            if (timer < matchingRecipe.Time)
                return;

            matchingRecipe.ConsumeIngredients(slots);
            matchingRecipe.CreateProducts(slots);

            timer = 0;
            activeRecipeIndex = matchingIndex;
            completedThisTick = true;
            completedRecipeTime = matchingRecipe.Time;
        }

        private void ResetProgress()
        {
            timer = 0;
            activeRecipeIndex = -1;
            completedThisTick = false;
            completedRecipeTime = 0;
        }

        public override void SaveData(TagCompound tag)
        {
            InitializeSlots();

            tag["slot0"] = slots[0];
            tag["slot1"] = slots[1];
            tag["slot2"] = slots[2];
            tag["slot3"] = slots[3];
            tag["timer"] = timer;
            tag["activeRecipeIndex"] = activeRecipeIndex;
        }

        public override void LoadData(TagCompound tag)
        {
            slots = new Item[4];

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

            timer = tag.GetInt("timer");
            activeRecipeIndex = tag.ContainsKey("activeRecipeIndex")
                ? tag.GetInt("activeRecipeIndex")
                : -1;

            completedThisTick = false;
            completedRecipeTime = 0;

            InitializeSlots();
        }

        public override void NetSend(BinaryWriter writer)
        {
            InitializeSlots();

            for (int i = 0; i < slots.Length; i++)
                ItemIO.Send(slots[i], writer, writeStack: true);

            writer.Write(timer);
            writer.Write(activeRecipeIndex);
        }

        public override void NetReceive(BinaryReader reader)
        {
            slots = new Item[4];

            for (int i = 0; i < slots.Length; i++)
                slots[i] = ItemIO.Receive(reader, readStack: true);

            timer = reader.ReadInt32();
            activeRecipeIndex = reader.ReadInt32();
            completedThisTick = false;
            completedRecipeTime = 0;

            InitializeSlots();
        }

        public override bool IsTileValidForEntity(int x, int y)
        {
            Tile tile = Main.tile[x, y];

            return tile.HasTile &&
                   tile.TileType == ModContent.TileType<Tiles.ExtractorTile>();
        }
    }
}
