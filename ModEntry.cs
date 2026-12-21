
using System;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private bool autoEnabled = false;
        private bool inputSupported = false;
        private int timer = 0;

        public override void Entry(IModHelper helper)
        {
            Monitor.Log("AI Brain v3 loaded!", LogLevel.Info);

            var pressMethod = helper.Input.GetType().GetMethod(
                "Press",
                new[] { typeof(SButton) }
            );

            inputSupported = pressMethod != null;

            Monitor.Log(
                inputSupported
                    ? "AI CONTROL: Input simulation available."
                    : "AI CONTROL: Input simulation unavailable in this SMAPI version.",
                LogLevel.Info
            );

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

            if (autoEnabled && !inputSupported)
            {
                Monitor.Log(
                    "AI: Cannot control movement through the current input API.",
                    LogLevel.Warn
                );
            }
        }

        private void OnUpdate(
            object? sender,
            OneSecondUpdateTickedEventArgs e)
        {
            if (!Context.IsWorldReady || !autoEnabled)
                return;

            timer++;

            if (timer < 10)
                return;

            timer = 0;

            var player = Game1.player;

            Monitor.Log(
                $"AI STATUS: {Game1.currentSeason} " +
                $"{Game1.dayOfMonth} | Time {Game1.timeOfDay} | " +
                $"Energy {player.Stamina:0}/{player.MaxStamina:0}",
                LogLevel.Info
            );
        }
    }
}
