using Assets.Scripts._4.CORE.Extensions;
using BlackFace.Libraries.Modules.UIModule;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets._Project.Core.Modules.Tracking.Modified
{
    public class TrackingButtonController : MonoBehaviour
    {
        private void Start()
        {
            GetComponent<Button>()?.onClick.AddListener(OnTracking);
        }

        private void OnTracking()
        {
            FirebaseEvent.button_click.Send(new FirebaseEventConfig()
            {
                source = UIManager.Instance.GetLastFeature().ToString().ToUnderscoreCase(),
                sourceId = gameObject.name,
            });
        }
    }
}