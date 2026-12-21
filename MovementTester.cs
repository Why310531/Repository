
using Microsoft.Xna.Framework;
using StardewModdingAPI;
using StardewValley;
using StardewValley.Pathfinding;

namespace AIAutoPlayer
{
    public class MovementTester
    {
        public bool TryMoveRight()
        {
            if (!Context.IsWorldReady ||
                Game1.currentLocation == null ||
                Game1.currentLocation.map == null)
                return false;

            var player = Game1.player;

            int x = (int)System.Math.Floor(
                player.Position.X / Game1.tileSize
            );

            int y = (int)System.Math.Floor(
                player.Position.Y / Game1.tileSize
            );

            int targetX = x + 1;

            if (targetX >= Game1.currentLocation.map
                .Layers[0].LayerWidth)
                return false;

            player.Halt();

            player.controller = new PathFindController(
                player,
                Game1.currentLocation,
                new Point(targetX, y),
                2
            );

            return player.controller != null;
        }
    }
}
