using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace Assets._Project.Core.Extensions.UI
{
    internal class UI_CloseWithFade : MonoBehaviour
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        [Tooltip("Button close, not necessarily ref")]
        private Button _closeButton;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Tooltip("Button close, not necessarily ref")]
        private CanvasGroup _canvasGrp;

        private void Start()
        {
            _closeButton = _closeButton ??= GetComponent<Button>();
            _canvasGrp = _canvasGrp ??= GetComponent<CanvasGroup>();
            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(OnClose);
            }
        }

        private void OnClose()
        {
            if (_canvasGrp != null)
            {
                _canvasGrp.DOFade(0, .3f).OnComplete(() =>
                {
                    _canvasGrp.gameObject.SetActive(false);
                    _canvasGrp.alpha = 1;
                });
            }
        }
    }
}