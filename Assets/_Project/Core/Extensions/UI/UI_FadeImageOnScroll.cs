using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class UI_FadeImageOnScroll : MonoBehaviour
    {
        [SerializeField] [TabGroup("Cấu hình")]
        private ScrollRect _scrollView;

        [FormerlySerializedAs("_imageToFade")] [SerializeField] [TabGroup("Cấu hình")]
        private CanvasGroup _objectToFade;

        [SerializeField] [TabGroup("Cấu hình")] [Min(-1), MaxValue(1)]
        private float _percentStartFade;

        void Update()
        {
            float scrollPos = 0 - _scrollView.verticalNormalizedPosition;
            if (scrollPos > _percentStartFade)
            {
                float alpha = Mathf.Lerp(1, 0, (scrollPos - _percentStartFade) / 0.1f);
                _objectToFade.alpha = alpha;
                if (alpha < 0.01)
                {
                    _objectToFade.gameObject.SetActive(false);
                }
                else
                {
                    _objectToFade.gameObject.SetActive(true);
                }
            }
            else
            {
                _objectToFade.gameObject.SetActive(true);
                _objectToFade.alpha = 1;
            }
        }
    }
}