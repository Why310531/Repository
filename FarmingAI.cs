
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using StardewValley;

namespace AIAutoPlayer
{
    public class FarmingAI
    {
        private CropScanner scanner = new CropScanner();

        public string GetNextTask()
        {
            var player = Game1.player;

            float energy = player.Stamina /
                System.Math.Max(1f, player.MaxStamina);

            if (Game1.timeOfDay >= 2300)
                return "Prepare for sleep";

            if (energy < 0.20f)
                return "Recover energy";

            int ready = scanner.CountReadyCrops();
            int total = scanner.CountCrops();

            if (ready > 0)
                return "Harvest ready crops: " + ready;

            if (total > 0)
                return "Check crops: " + total;

            if (Game1.timeOfDay < 1000)
                return "Check farm";

            if (Game1.timeOfDay < 1600)
                return "Collect resources";

            if (Game1.timeOfDay < 1900)
                return "Finish farm work";

            return "Return home";
        }

        public List<string> GetKnownCrops()
        {
            return scanner.GetCropIds();
        }

        public List<Point> GetCropPositions()
        {
            return scanner.GetCropPositions();
        }
    }
}
