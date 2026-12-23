using System.Collections.Generic;
using System.IO;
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

        public override void Update()
        {
            InitializeSlots();

            IReadOnlyList<ExtractorRecipe> recipes = ExtractorRecipeSystem.Recipes;

            if (recipes == null || recipes.Count == 0)
            {
                ResetProgress();
                return;
            }

            int matchingIndex = -1;
            ExtractorRecipe matchingRecipe = null;

            for (int i = 0; i < recipes.Count; i++)
            {
                if (recipes[i].MatchesInputs(slots))
                {
                    matchingIndex = i;
                    matchingRecipe = recipes[i];
                    break;
                }
            }

            if (matchingRecipe == null || !matchingRecipe.CanAcceptProducts(slots))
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
        }

        private void ResetProgress()
        {
            timer = 0;
            activeRecipeIndex = -1;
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
