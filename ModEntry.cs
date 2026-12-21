
using System.Linq;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private int secondsSinceLastThink = 0;
        private string lastDecision = "";
        private bool autoEnabled = false;

        public override void Entry(IModHelper helper)
        {
            Monitor.Log("AI Brain v2 loaded!", LogLevel.Info);

            helper.Events.GameLoop.DayStarted += OnDayStarted;
            helper.Events.GameLoop.OneSecondUpdateTicked += OnOneSecondUpdateTicked;
            helper.Events.Input.ButtonPressed += OnButtonPressed;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || e.Button != SButton.F6)
                return;

            autoEnabled = !autoEnabled;

            Monitor.Log(
                autoEnabled ? "AUTO PLAY: ON" : "AUTO PLAY: OFF",
                LogLevel.Info
            );

            lastDecision = "";
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            secondsSinceLastThink = 0;
            lastDecision = "";

            Monitor.Log("AI: New day. Planning activities.", LogLevel.Info);
        }

        private void OnOneSecondUpdateTicked(
            object? sender,
            OneSecondUpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || !autoEnabled)
                return;

            secondsSinceLastThink++;

            if (secondsSinceLastThink < 10)
                return;

            secondsSinceLastThink = 0;

            var player = Game1.player;

            int emptySlots = player.Items.Count(item => item is null);
            int usedSlots = player.Items.Count(item => item is not null);

            string decision = Think(
                player.Stamina,
                player.MaxStamina,
                Game1.timeOfDay,
                emptySlots
            );

            if (decision != lastDecision)
            {
                lastDecision = decision;

                Monitor.Log(
                    $"AI BRAIN: {decision} | " +
                    $"Energy: {player.Stamina:0}/{player.MaxStamina:0} | " +
                    $"Money: {player.Money}g | " +
                    $"Inventory: {usedSlots} used, {emptySlots} empty",
                    LogLevel.Info
                );
            }
        }

        private string Think(
            float stamina,
            float maxStamina,
            int time,
            int emptySlots)
        {
            float energy = stamina / System.Math.Max(1f, maxStamina);

            if (time >= 2300)
                return "BEDTIME: Prepare to sleep.";

            if (energy <= 0.20f)
                return "RECOVERY: Energy is low.";

            if (time >= 1900)
                return "EVENING: Return and organize the farm.";

            if (emptySlots <= 2)
                return "INVENTORY: Make room in the backpack.";

            if (time < 1000)
                return "MORNING: Prioritize farm care.";

            if (time < 1600)
                return "DAYTIME: Prioritize the main daily task.";

            return "AFTERNOON: Finish tasks and prepare for evening.";
        }
    }
}
