
using Microsoft.Xna.Framework;
using StardewValley;
using StardewValley.Pathfinding;

namespace AIAutoPlayer
{
    public class MovementTester
    {
        public bool TryMoveRight()
        {
            if (!Context.IsWorldReady ||
                Game1.currentLocation == null)
                return false;

            int x = Game1.player.getTileX();
            int y = Game1.player.getTileY();

            int targetX = x + 1;

            if (targetX >= Game1.currentLocation.map
                .Layers[0].LayerWidth)
                return false;

            Game1.player.Halt();

            Game1.player.controller =
                new PathFindController(
                    Game1.player,
                    Game1.currentLocation,
                    new Point(targetX, y),
                    2
                );

            return Game1.player.controller != null;
        }
    }
}
