using System.Collections.Generic;
using BlackFace.Libraries.Modules.UIModule;
using TigerForge;
using UnityEngine;

namespace MergeTwo
{
    public static class TutorialSpecial
    {


        private static List<TutorialStep> tutorialStepSpecial = new List<TutorialStep>()
        {
            TutorialStep.UpgradeBuild
        };
        

        // static TutorialSpecial()
        // {
        //     isOpenTutorialSpecial = false;
        //     EventManager.StartListening(EventName.TutSpecial, CheckTutorialUpgradeBuild);
        // }

        public static void Init()
        {
            EventManager.StartListening(EventName.TutSpecial, CheckTutorialUpgradeBuild);
        }

        public static bool IsTutorialSpecial(TutorialStep step)
        {
            return tutorialStepSpecial.Contains(step);
        }

        public static void CheckTutorialUpgradeBuild()
        {
            if(TutorialContainer.IsOtherLocationTutorialRunning(new List<Location>()
               {
                   Location.UpgradeBuild,
                   Location.ClickInfoNewEquipment
               })) return;

            EventManager.EmitEvent(EventName.CheckTutSpecial);
        }
    }
}