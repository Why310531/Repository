
using StardewValley;

namespace AIAutoPlayer
{
    public class TaskPlanner
    {
        public string CurrentTask { get; private set; } = "Idle";

        public string Think()
        {
            var player = Game1.player;

            float energy = player.Stamina /
                System.Math.Max(1f, player.MaxStamina);

            int emptySlots = 0;

            foreach (var item in player.Items)
            {
                if (item == null)
                    emptySlots++;
            }

            int time = Game1.timeOfDay;

            // Priority 1: Sleep
            if (time >= 2300)
                return SetTask("Prepare to sleep");

            // Priority 2: Recover energy
            if (energy <= 0.20f)
                return SetTask("Recover energy");

            // Priority 3: Inventory management
            if (emptySlots <= 1)
                return SetTask("Organize inventory");

            // Priority 4: Evening routine
            if (time >= 1900)
                return SetTask("Return to farm");

            // Priority 5: Morning routine
            if (time < 1000)
                return SetTask("Morning farm routine");

            // Priority 6: Main activity
            if (time < 1600)
                return SetTask("Choose main daily activity");

            return SetTask("Finish daily tasks");
        }

        private string SetTask(string task)
        {
            CurrentTask = task;
            return CurrentTask;
        }
    }
}
