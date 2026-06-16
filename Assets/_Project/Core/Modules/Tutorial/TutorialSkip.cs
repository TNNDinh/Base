using System;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public class TutorialSkip : MonoBehaviour
    {
        public Button nextStep;
        public Button skipAll;
        public Button clickOutSide;
        public Button nextStepInSide;
        private Action action;

        private void Awake()
        {
            nextStepInSide.onClick.AddListener(OnClick);
            nextStep.onClick.AddListener(OnClick);
            skipAll.onClick.AddListener(OnSkipAll);
            clickOutSide.onClick.AddListener(ClickOutSide);
        }

        public void ShowSkip(bool nextStep, bool skipAll)
        {
            this.nextStep.gameObject.SetActive(nextStep);
            this.skipAll.gameObject.SetActive(skipAll);
        }

        private void OnEnable()
        {
            EventManager.StartListening(nameof(EventName.FocusTutorial), UpdateRectBtn);
        }

        private void OnDisable()
        {
            // EventManager.StopListening(nameof(EventName.FocusTutorial), UpdateRectBtn);
        }

        private void UpdateRectBtn()
        {
            var data = EventManager.GetData(nameof(EventName.FocusTutorial));
            if (data is RectTransform rect)
            {
                var rectTransform = (RectTransform)nextStepInSide.transform;
                TutorialContainer.ChangeRect(rectTransform, rect);
            }
        }

        private void ClickOutSide()
        {
            EventManager.EmitEvent(nameof(EventName.ClickOutSide));
        }

        public void SetInteract(bool interactable)
        {
            clickOutSide.interactable = interactable;
            nextStep.interactable = interactable;
            skipAll.interactable = interactable;
        }

        private void OnSkipAll()
        {
            DataPlayer.GetModule<PlayerTutorial>().SetCompleteAllTut();
            TutorialContainer.CancelUniTask();
            TutorialContainer.SetCurrentStep(TutorialStep.None);
            TutorialService.TurnOnEventSystem();
            TutorialContainer.HideFinger();
            TutorialContainer.HideAll();
            // EventManager.EmitEvent(EventName.GamePlay.UnPaused);
        }

        private void OnClick()
        {
            gameObject.SetActive(false);
            action?.Invoke();
            TutorialContainer.HideFinger();
        }

        public void SetAction(Action action)
        {
            this.action = action;
            transform.SetAsLastSibling();
        }
    }
}
