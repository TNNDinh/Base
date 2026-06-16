using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class UI_ButtonCustom : Button
    {
        public GameObject DisableObject;

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            if (DisableObject != null)
            {
                DisableObject?.SetActive(!IsInteractable());
                targetGraphic.gameObject.SetActive(IsInteractable());
            }
        }
    }
}