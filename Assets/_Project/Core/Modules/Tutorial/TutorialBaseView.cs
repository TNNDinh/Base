using System;
using System.Collections;
using BlackFace.Libraries.Modules.UIModule;
using TigerForge;
using Unity.VisualScripting;
using UnityEngine;

namespace Game.Runtime
{
    public class TutorialBaseView : MonoBehaviour
    {
        protected const float TimeIn = 0.7f;
        protected const float TimeOut = 0.7f;
        protected bool isInteract;
        public float timeRemain = 2;
        public CanvasGroup canvasGroup;

        private void OnValidate()
        {
            if (canvasGroup == null)
            {
                if (!transform.TryGetComponent<CanvasGroup>(out canvasGroup))
                {
                    canvasGroup = transform.AddComponent<CanvasGroup>();
                }
            }
        }

        protected virtual void OnEnable()
        {
            EventManager.StartListening(nameof(EventName.OnChangedScene), ResetSortingOrder);
            EventManager.StartListening(nameof(EventName.OnShowFeature), ResetSortingOrder);
        }
        protected virtual void OnDisable()
        {
            EventManager.StopListening(nameof(EventName.OnChangedScene), ResetSortingOrder);
            EventManager.StopListening(nameof(EventName.OnShowFeature), ResetSortingOrder);
        }
        
        protected virtual void ResetSortingOrder()
        {
            Canvas ThisCanvas = GetComponent<Canvas>();
            if (ThisCanvas != null)
            {
                int layer = UIManager.Instance.GetCurrentLayer();
                ThisCanvas.sortingOrder = layer + 1 ;
            }
        }

        private void Awake()
        {
            canvasGroup.alpha = 0;
        }

        private void RegisEvent()
        {
            EventManager.StartListening(nameof(EventName.ClearAllTut),this.Back);
            
        }

        public virtual async void Run()
        {
            TutorialService.TurnOnEventSystem();
            TutorialContainer.SetSkipAction(Skip);
        }

        protected virtual void CallBack()
        {
        }

        protected virtual void Back()
        {
            TutorialContainer.HideSkip();
            TutorialContainer.HideFinger();
            CallBack();
            //gameObject.SetActive(false);
            Destroy(this.gameObject);
            UIManager.EnableTouch(true);
        }

        protected void ClearTut()
        {
            TutorialContainer.HideFinger();
            GetComponent<FeatureBaseController>()?.CloseMe();
        }

        public virtual void Skip()
        {
            TutorialContainer.CancelUniTask();
            Back();
        }
    }
}
