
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

            int time = Game1.timeOfDay;

            if (time >= 2300)
                return SetTask("Prepare to sleep");

            if (energy <= 0.20f)
                return SetTask("Recover energy");

            if (time >= 1900)
                return SetTask("Return to farm");

            if (time < 1000)
                return SetTask("Morning farm routine");

            if (time < 1600)
                return SetTask("Main daily activity");

            return SetTask("Finish daily tasks");
        }

        private string SetTask(string task)
        {
            CurrentTask = task;
            return CurrentTask;
        }
    }
}

