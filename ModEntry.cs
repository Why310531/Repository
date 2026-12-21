
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace AIAutoPlayer
{
    public class ModEntry : Mod
    {
        private bool autoEnabled = false;
        private int timer = 0;
        private TaskPlanner planner = new TaskPlanner();
        private string lastTask = "";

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
            lastTask = "";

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

            string task = planner.Think();

            if (task != lastTask)
            {
                lastTask = task;

                Monitor.Log(
                    "AI CURRENT TASK: " + task,
                    LogLevel.Info
                );
            }
        }
    }
}
