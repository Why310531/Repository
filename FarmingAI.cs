
using StardewValley;

namespace AIAutoPlayer
{
    public class FarmingAI
    {
        public string GetNextTask()
        {
            var player = Game1.player;

            float energy = player.Stamina /
                System.Math.Max(1f, player.MaxStamina);

            if (Game1.timeOfDay >= 2300)
                return "Prepare for sleep";

            if (energy < 0.20f)
                return "Recover energy";

            if (Game1.timeOfDay < 1000)
                return "Check crops and farm";

            if (Game1.timeOfDay < 1200)
                return "Water crops";

            if (Game1.timeOfDay < 1600)
                return "Collect resources";

            if (Game1.timeOfDay < 1900)
                return "Finish farm work";

            return "Return home";
        }
    }
}
