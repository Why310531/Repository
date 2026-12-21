
using System;
using System.Reflection;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private IModHelper modHelper = null!;
        private MethodInfo? pressMethod;
        private bool autoEnabled = false;
        private int testTicks = 0;

        public override void Entry(IModHelper helper)
        {
            modHelper = helper;

            pressMethod = helper.Input.GetType().GetMethod(
                "Press",
                new[] { typeof(SButton) }
            );

            Monitor.Log("AI Movement Test loaded.", LogLevel.Info);

            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.GameLoop.UpdateTicked += OnUpdateTicked;
        }

        private void OnButtonPressed(
            object? sender,
            ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.F6)
            {
                autoEnabled = !autoEnabled;
                testTicks = 0;

                Monitor.Log(
                    autoEnabled ? "AUTO PLAY: ON" : "AUTO PLAY: OFF",
                    LogLevel.Info
                );
            }

            if (e.Button == SButton.F7 && autoEnabled)
            {
                if (pressMethod == null)
                {
                    Monitor.Log("Movement API unavailable.", LogLevel.Warn);
                    return;
                }

                testTicks = 60;
                Monitor.Log("MOVEMENT TEST: START", LogLevel.Info);
            }
        }

        private void OnUpdateTicked(
            object? sender,
            UpdateTickedEventArgs e)
        {
            if (testTicks <= 0 || !Context.IsWorldReady)
                return;

            try
            {
                pressMethod!.Invoke(
                    modHelper.Input,
                    new object[] { SButton.D }
                );

                testTicks--;

                if (testTicks == 0)
                    Monitor.Log("MOVEMENT TEST: FINISHED", LogLevel.Info);
            }
            catch (Exception ex)
            {
                testTicks = 0;

                Monitor.Log(
                    "MOVEMENT TEST ERROR: " + ex.Message,
                    LogLevel.Error
                );
            }
        }
    }
}
