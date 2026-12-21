
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Pathfinding;
using StardewValley.TerrainFeatures;

namespace AIAutoPlayer
{
    public class MovementTester
    {
        public bool TryMoveRight()
        {
            if (!Context.IsWorldReady ||
                Game1.currentLocation == null)
                return false;

            var location = Game1.currentLocation;
            var player = Game1.player;

            Point playerTile = player.TilePoint;

            PathFindController bestController = null;
            int bestDistance = int.MaxValue;

            foreach (var tile in location.terrainFeatures.Keys)
            {
                if (!(location.terrainFeatures[tile] is HoeDirt dirt))
                    continue;

                if (dirt.crop == null ||
                    !dirt.crop.fullyGrown.Value)
                    continue;

                int cropX = (int)tile.X;
                int cropY = (int)tile.Y;

                Point[] targets =
                {
                    new Point(cropX - 1, cropY),
                    new Point(cropX + 1, cropY),
                    new Point(cropX, cropY - 1),
                    new Point(cropX, cropY + 1)
                };

                foreach (Point target in targets)
                {
                    if (target.X < 0 || target.Y < 0 ||
                        target.X >= location.map.Layers[0].LayerWidth ||
                        target.Y >= location.map.Layers[0].LayerHeight)
                        continue;

                    int distance =
                        System.Math.Abs(target.X - playerTile.X) +
                        System.Math.Abs(target.Y - playerTile.Y);

                    if (distance >= bestDistance)
                        continue;

                    var controller = new PathFindController(
                        player,
                        location,
                        target,
                        2
                    );

                    if (controller.pathToEndPoint == null ||
                        controller.pathToEndPoint.Count == 0)
                        continue;

                    bestController = controller;
                    bestDistance = distance;
                }
            }

            if (bestController == null)
                return false;

            player.Halt();
            player.controller = bestController;

            return true;
        }
    }
}
