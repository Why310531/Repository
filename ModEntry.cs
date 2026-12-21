
using StardewModdingAPI;
using StardewModdingAPI.Events;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        public override void Entry(IModHelper helper)
        {
            Monitor.Log(
                "AI Auto Player has loaded!",
                LogLevel.Info
            );

            helper.Events.GameLoop.DayStarted += OnDayStarted;
        }

        private void OnDayStarted(
            object? sender,
            DayStartedEventArgs e
        )
        {
            Monitor.Log(
                "AI Auto Player detected a new day.",
                LogLevel.Info
            );
        }
    }
}
