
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
        private FarmingAI farmingAI = new FarmingAI();

        private string lastTask = "";

        public override void Entry(IModHelper helper)
        {
            Monitor.Log("AI Auto Player loaded. Press F6 to toggle.", LogLevel.Info);

            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.GameLoop.OneSecondUpdateTicked += OnUpdate;
        }

        private void OnButtonPressed(
            object? sender,
            ButtonPressedEventArgs e)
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

            string mainTask = planner.Think();
            string farmTask = farmingAI.GetNextTask();

            string selectedTask = mainTask;

            if (mainTask == "Morning farm routine" ||
                mainTask == "Choose main daily activity" ||
                mainTask == "Finish daily tasks")
            {
                selectedTask = farmTask;
            }

            if (selectedTask != lastTask)
            {
                lastTask = selectedTask;

                Monitor.Log(
                    "AI CURRENT TASK: " + selectedTask,
                    LogLevel.Info
                );
            }
        }
    }
}
