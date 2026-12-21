
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private int secondsSinceLastReport = 0;

        public override void Entry(IModHelper helper)
        {
            Monitor.Log(
                "AI Auto Player has loaded!",
                LogLevel.Info
            );

            helper.Events.GameLoop.DayStarted += OnDayStarted;

            helper.Events.GameLoop.OneSecondUpdateTicked += OnOneSecondUpdateTicked;
        }

        private void OnDayStarted(
            object? sender,
            DayStartedEventArgs e
        )
        {
            secondsSinceLastReport = 0;

            Monitor.Log(
                "AI: A new day has started. Planning activities...",
                LogLevel.Info
            );
        }

        private void OnOneSecondUpdateTicked(
            object? sender,
            OneSecondUpdateTickedEventArgs e
        )
        {
            if (!Context.IsWorldReady)
                return;

            secondsSinceLastReport++;

            if (secondsSinceLastReport < 10)
                return;

            secondsSinceLastReport = 0;

            var player = Game1.player;

            Monitor.Log(
                $"AI STATUS | Season: {Game1.currentSeason} | " +
                $"Day: {Game1.dayOfMonth} | " +
                $"Time: {Game1.timeOfDay} | " +
                $"Money: {player.Money}g | " +
                $"Energy: {player.Stamina:0}/{player.MaxStamina:0}",
                LogLevel.Info
            );
        }
    }
}
