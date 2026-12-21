
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private int secondsSinceLastThink = 0;
        private string lastDecision = "";

        public override void Entry(IModHelper helper)
        {
            Monitor.Log("AI Brain v1 loaded!", LogLevel.Info);

            helper.Events.GameLoop.DayStarted += OnDayStarted;
            helper.Events.GameLoop.OneSecondUpdateTicked += OnOneSecondUpdateTicked;
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            secondsSinceLastThink = 0;
            lastDecision = "";

            Monitor.Log("AI: New day. Creating daily plan.", LogLevel.Info);
        }

        private void OnOneSecondUpdateTicked(
            object? sender,
            OneSecondUpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            secondsSinceLastThink++;

            if (secondsSinceLastThink < 10)
                return;

            secondsSinceLastThink = 0;

            var player = Game1.player;

            string decision = Think(
                player.Stamina,
                player.MaxStamina,
                Game1.timeOfDay
            );

            if (decision != lastDecision)
            {
                lastDecision = decision;

                Monitor.Log(
                    "AI BRAIN: " + decision,
                    LogLevel.Info
                );
            }
        }

        private string Think(float stamina, float maxStamina, int time)
        {
            float energyPercent = stamina / Math.Max(1f, maxStamina);

            // Priority 1: Prepare for sleep
            if (time >= 2300)
                return "BEDTIME: Prepare to sleep.";

            // Priority 2: Finish the day
            if (time >= 1900)
                return "EVENING: Return to farm and organize inventory.";

            // Priority 3: Protect energy
            if (energyPercent <= 0.20f)
                return "LOW ENERGY: Stop demanding work and recover.";

            // Priority 4: Morning routine
            if (time < 1000)
                return "MORNING: Prioritize farm and animal care.";

            // Priority 5: Main daytime work
            if (time < 1600)
                return "DAYTIME: Prioritize farming, fishing or resource gathering.";

            // Priority 6: Afternoon
            return "AFTERNOON: Finish tasks and prepare for evening.";
        }
    }
}
