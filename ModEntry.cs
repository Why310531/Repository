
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
        private CropMemory cropMemory = new CropMemory();
        private MovementTester movementTester = new MovementTester();

        private string lastTask = "";
        private string lastCropSummary = "";

        public override void Entry(IModHelper helper)
        {
            Monitor.Log(
                "AI Auto Player loaded. F6 = AI, F7 = Move test.",
                LogLevel.Info
            );

            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.GameLoop.OneSecondUpdateTicked += OnUpdate;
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
                timer = 0;
                lastTask = "";
                lastCropSummary = "";

                Monitor.Log(
                    autoEnabled ? "AUTO PLAY: ON" : "AUTO PLAY: OFF",
                    LogLevel.Info
                );
            }

            if (e.Button == SButton.F7)
            {
                bool result = movementTester.TryMoveRight();

                Monitor.Log(
                    result
                        ? "MOVE TEST: PATH REQUESTED"
                        : "MOVE TEST: FAILED",
                    LogLevel.Info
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

            string mainTask = planner.Think();
            string farmTask = farmingAI.GetNextTask();

            cropMemory.Update(
                farmingAI.GetKnownCrops(),
                farmingAI.GetCropPositions()
            );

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

            string cropSummary = "";

            foreach (var pair in cropMemory.GetAll())
            {
                cropSummary += pair.Key + " x" + pair.Value + ", ";
            }

            cropSummary += "Positions: " +
                cropMemory.GetPositions().Count;

            if (cropSummary != lastCropSummary)
            {
                lastCropSummary = cropSummary;

                Monitor.Log(
                    "AI CROP MEMORY: " + cropSummary,
                    LogLevel.Info
                );
            }
        }
    }
}
