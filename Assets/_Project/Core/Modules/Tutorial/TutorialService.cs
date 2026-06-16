using System;
using BlackFace.Libraries.Modules.UIModule;
using UnityEditor;
using UnityEngine.EventSystems;

public static class TutorialService
{
    public static TutorialStep[] TutorialStepList = (TutorialStep[])Enum.GetValues(typeof(TutorialStep));
    private static EventSystem eventSystem;
    public static bool IsSkipTut;

    public static bool IsAnyTutorialRunning()
    {
        // Fast-fail on the known terminal / inactive states.
        if (TutorialContainer.isCompletedTut) return false;
        if (!TutorialContainer.isRunning) return false;

        // Validate that we still have at least one open tutorial in memory.
        if (TutorialContainer.locationDict == null || TutorialContainer.locationDict.Count == 0) return false;

        foreach (var pair in TutorialContainer.locationDict)
        {
            if (pair.Value == null) continue;

            foreach (var data in pair.Value)
            {
                if (data == null) continue;
                if (data.status == TutorialStatus.Open)
                {
                    return true;
                }
            }
        }

        return false;
    }

    public static void TurnOffEventSystem()
    {
        //if (eventSystem == null)
        //    eventSystem = EventSystem.current;
        //eventSystem.enabled = false;
        UIManager.EnableTouch(false);
    }

    public static void TurnOnEventSystem()
    {
        //if (eventSystem == null)
        //    eventSystem = EventSystem.current;
        //eventSystem.enabled = true;
        UIManager.EnableTouch(true);
    }
}
