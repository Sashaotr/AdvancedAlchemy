using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.GameContent.Generation;
using Terraria.ID;
using Terraria.IO;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.WorldBuilding;
using AdvancedAlchemy.Content.Tiles.Coals;

namespace AdvancedAlchemy.Content.Systems
{
    public class AnthraciteWorldGenSystem : ModSystem
    {
        private const double VeinAttemptsPerTile = 0.0001;
        private const int MinimumVeinSize = 10;
        private const int MaximumVeinSize = 20;
        private const int WorldEdgeMargin = 40;
        private const int UnderworldMargin = 250;

        public override void ModifyWorldGenTasks(List<GenPass> tasks, ref double totalWeight)
        {
            int shiniesIndex = tasks.FindIndex(pass => pass.Name.Equals("Shinies"));
            if (shiniesIndex == -1)
                return;

            const float passWeight = 100f;
            tasks.Insert(shiniesIndex + 1, new AnthraciteOrePass(passWeight));
            totalWeight += passWeight;
        }

        private sealed class AnthraciteOrePass : GenPass
        {
            public AnthraciteOrePass(float weight) : base("AdvancedAlchemy: Anthracite", weight)
            {
            }

            protected override void ApplyPass(GenerationProgress progress, GameConfiguration configuration)
            {
                progress.Message = Language.GetTextValue("Mods.AdvancedAlchemy.WorldGen.Anthracite");

                int minimumDepth = Math.Max((int)Main.rockLayer, GenVars.lavaLine);
                int maximumDepth = Main.maxTilesY - UnderworldMargin;
                int minimumX = WorldEdgeMargin;
                int maximumX = Main.maxTilesX - WorldEdgeMargin;

                if (maximumDepth <= minimumDepth || maximumX <= minimumX)
                {
                    progress.Set(1f);
                    return;
                }

                int baseVeinCount = Math.Max(
                    1,
                    (int)(Main.maxTilesX * Main.maxTilesY * VeinAttemptsPerTile)
                );

                int jungleMinimumX = Math.Max(WorldEdgeMargin, GenVars.jungleMinX);
                int jungleMaximumX = Math.Min(Main.maxTilesX - WorldEdgeMargin, GenVars.jungleMaxX);
                bool hasJungleBounds = GenVars.jungleMinX >= 0 &&
                                       GenVars.jungleMaxX > GenVars.jungleMinX &&
                                       jungleMaximumX > jungleMinimumX;

                int additionalJungleVeins = 0;
                if (hasJungleBounds)
                {
                    double jungleWidthRatio = (jungleMaximumX - jungleMinimumX) / (double)Main.maxTilesX;
                    additionalJungleVeins = (int)Math.Round(
                        baseVeinCount * jungleWidthRatio,
                        MidpointRounding.AwayFromZero
                    );
                }

                int totalVeinAttempts = baseVeinCount + additionalJungleVeins;
                int completedAttempts = 0;

                for (int i = 0; i < baseVeinCount; i++)
                {
                    TryGenerateVein(minimumX, maximumX, minimumDepth, maximumDepth);
                    completedAttempts++;
                    progress.Set(completedAttempts / (float)totalVeinAttempts);
                }

                for (int i = 0; i < additionalJungleVeins; i++)
                {
                    TryGenerateVein(jungleMinimumX, jungleMaximumX, minimumDepth, maximumDepth);
                    completedAttempts++;
                    progress.Set(completedAttempts / (float)totalVeinAttempts);
                }

                progress.Set(1f);
            }
        }

        private static bool TryGenerateVein(int minimumX, int maximumX, int minimumY, int maximumY)
        {
            const int centerSearchAttempts = 40;
            int targetSize = WorldGen.genRand.Next(MinimumVeinSize, MaximumVeinSize + 1);

            for (int attempt = 0; attempt < centerSearchAttempts; attempt++)
            {
                int centerX = WorldGen.genRand.Next(minimumX, maximumX);
                int centerY = WorldGen.genRand.Next(minimumY, maximumY);

                if (!CanReplaceTile(centerX, centerY))
                    continue;

                List<Point> vein = new List<Point>(targetSize);
                List<Point> frontier = new List<Point>();
                HashSet<int> discovered = new HashSet<int>();

                vein.Add(new Point(centerX, centerY));
                AddFrontier(centerX, centerY, minimumX, maximumX, minimumY, maximumY, frontier, discovered);

                while (vein.Count < targetSize && frontier.Count > 0)
                {
                    int frontierIndex = WorldGen.genRand.Next(frontier.Count);
                    Point candidate = frontier[frontierIndex];
                    frontier.RemoveAt(frontierIndex);

                    if (!CanReplaceTile(candidate.X, candidate.Y))
                        continue;

                    vein.Add(candidate);
                    AddFrontier(
                        candidate.X,
                        candidate.Y,
                        minimumX,
                        maximumX,
                        minimumY,
                        maximumY,
                        frontier,
                        discovered
                    );
                }

                if (vein.Count != targetSize)
                    continue;

                ushort oreType = (ushort)ModContent.TileType<AnthraciteOreTile>();
                foreach (Point point in vein)
                    PlaceOre(point.X, point.Y, oreType);

                return true;
            }

            return false;
        }

        private static bool CanReplaceTile(int x, int y)
        {
            if (!WorldGen.InWorld(x, y, 2))
                return false;

            Tile tile = Main.tile[x, y];
            if (!tile.HasTile)
                return false;

            return tile.TileType == TileID.Stone ||
                   tile.TileType == TileID.Mud ||
                   tile.TileType == TileID.Ebonstone ||
                   tile.TileType == TileID.Crimstone ||
                   tile.TileType == TileID.Pearlstone;
        }

        private static void PlaceOre(int x, int y, ushort oreType)
        {
            Tile tile = Main.tile[x, y];
            tile.TileType = oreType;
            tile.TileFrameX = 0;
            tile.TileFrameY = 0;
        }

        private static void AddFrontier(
            int centerX,
            int centerY,
            int minimumX,
            int maximumX,
            int minimumY,
            int maximumY,
            List<Point> frontier,
            HashSet<int> discovered
        )
        {
            for (int offsetY = -1; offsetY <= 1; offsetY++)
            {
                for (int offsetX = -1; offsetX <= 1; offsetX++)
                {
                    if (offsetX == 0 && offsetY == 0)
                        continue;

                    int x = centerX + offsetX;
                    int y = centerY + offsetY;

                    if (x < minimumX || x >= maximumX || y < minimumY || y >= maximumY)
                        continue;

                    int key = x + y * Main.maxTilesX;
                    if (discovered.Add(key))
                        frontier.Add(new Point(x, y));
                }
            }
        }
    }
}
