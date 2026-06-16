using System;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public class TutorialInteractView : TutorialBaseView
    {
        private Action callBack;

        private void Awake()
        {
            isInteract = true;
            
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            EventManager.StartListening(EventName.CheatDoneTut, this.Back);
            EventManager.StartListening(nameof(EventName.ClearAllTut),this.ClearTut);
            // EventManager.StartListening(nameof(EventName.ClearAllTut), () =>
            // {
            //     Destroy(this.gameObject);
            // });
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            EventManager.StopListening(EventName.CheatDoneTut, this.Back);
            EventManager.StopListening(nameof(EventName.ClearAllTut), this.ClearTut);
        }

        protected void OnCallBack()
        {
            callBack?.Invoke();
            
            TutorialContainer.SetRectDefault();
        }

        public void SetCallBack(Action callback)
        {
            callBack = callback;
        }
        
        public override void Skip()
        {
            TutorialContainer.CancelUniTask();
            OnCallBack();
        }
    }
}
