
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private bool autoEnabled = false;
        private int timer = 0;

        public override void Entry(IModHelper helper)
        {
            Monitor.Log("AI Auto Player loaded. Press F6 to toggle.", LogLevel.Info);

            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.GameLoop.OneSecondUpdateTicked += OnUpdate;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady || e.Button != SButton.F6)
                return;

            autoEnabled = !autoEnabled;
            timer = 0;

            Monitor.Log(
                autoEnabled ? "AUTO PLAY: ON" : "AUTO PLAY: OFF",
                LogLevel.Info
            );
        }

        private void OnUpdate(object? sender, OneSecondUpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || !autoEnabled)
                return;

            timer++;

            if (timer < 10)
                return;

            timer = 0;

            var player = Game1.player;

            Monitor.Log(
                $"AI ACTIVE | {Game1.currentSeason} {Game1.dayOfMonth} | " +
                $"Time: {Game1.timeOfDay} | Energy: {player.Stamina:0}",
                LogLevel.Info
            );
        }
    }
}
