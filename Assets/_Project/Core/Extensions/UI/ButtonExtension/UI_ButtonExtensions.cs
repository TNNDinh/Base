using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    /// <summary>
    /// Control UI mở rộng cho button
    /// </summary>
    public class UI_ButtonExtensions : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler
    {
        #region Fields
        private RectTransform _rectTransform;
        private RectTransform RectTransform
        {
            get
            {
                if (_rectTransform == null)
                {
                    _rectTransform = GetComponent<RectTransform>();
                }
                return _rectTransform;
            }
            set { _rectTransform = value; }
        }

        #region Cấu hình hiển thị
        [SerializeField]
        [TabGroup("Cấu hình hiển thị")]
        [OnValueChanged("ApplyButtonSize")]
        [ValueDropdown("_buttonWidthSizeList")]
        [Title("Kích thước rộng")]
        [InfoBox("Kích thước Không hoạt động với anchor này.", infoMessageType: InfoMessageType.Error, VisibleIf = "@RectTransform.anchorMax.x != RectTransform.anchorMin.x || RectTransform.anchorMax.y != RectTransform.anchorMin.y")]
        private string _btnWidthSize;

        [SerializeField]
        [TabGroup("Cấu hình hiển thị")]
        [OnValueChanged("ApplyButtonSize")]
        [ValueDropdown("_buttonHightSizeList")]
        [Title("Kích thước cao")]
        [InfoBox("Kích thước Không hoạt động với anchor này.", infoMessageType: InfoMessageType.Error, VisibleIf = "@RectTransform.anchorMax.x != RectTransform.anchorMin.x || RectTransform.anchorMax.y != RectTransform.anchorMin.y")]
        private string _btnHightSize;

        private string[] _buttonWidthSizeList = _buttonWidthSize.Select(x => x.Value).ToArray();
        private string[] _buttonHightSizeList = _buttonHightSize.Select(x => x.Value).ToArray();

        private static Dictionary<float, string> _buttonWidthSize = new Dictionary<float, string>()
        {
            {50, "Width = 50"},
            {100, "Width = 100"},
            {150, "Width = 150"},
            {200, "Width = 200"},
            {250, "Width = 250"},
            {300, "Width = 300"},
            {350, "Width = 350"},
            {400, "Width = 400"},
            {450, "Width = 450"},
            {500, "Width = 500"},
            {550, "Width = 550"},
            {600, "Width = 600"},
        };

        private static Dictionary<float, string> _buttonHightSize = new Dictionary<float, string>()
        {
            {50, "High = 50"},
            {60, "High = 60"},
            {70, "High = 70"},
            {80, "High = 80"},
            {90, "High = 90"},
            {100, "High = 100"},
            {110, "High = 110"},
            {120, "High = 120"},
            {130, "High = 130"},
            {140, "High = 140"},
            {150, "High = 150"},
            {160, "High = 160"},
            {170, "High = 170"},
            {180, "High = 180"},
            {190, "High = 190"},
            {200, "High = 200"},
        };

        private float[] _textSizeList = new float[]
        {
            20,25,30,35,40,45,50,55,60,65,70,75,80,85,90,95,100,105,110
        };

        [SerializeField]
        [TabGroup("Cấu hình hiển thị")]
        [Title("Chữ trong button")]
        private Text _textButton;

        [SerializeField]
        [ShowIf("_textButton")]
        [TabGroup("Cấu hình hiển thị")]
        [OnValueChanged("ApplyTextSize")]
        [ValueDropdown("_textSizeList")]
        [Title("Kích thước chữ")]
        private float _textSize;

        private Vector2 _currentPivot;
        #endregion

        #region Cấu hình nhấn
        [SerializeField]
        [TabGroup("Cấu hình nhấn")]
        [Title("Thu nhỏ size khi nhấn hay không")]
        private bool _isChangeSizeOnClick = true;

        [SerializeField]
        [TabGroup("Cấu hình nhấn")]
        [ShowIf("_isChangeSizeOnClick", true)]
        [Title("Kích thước khi nhấn giữ (1 = 100%)")]
        private float _onDownScalePercent = 0.9f;

        [SerializeField]
        [TabGroup("Cấu hình nhấn")]
        [ShowIf("_isChangeSizeOnClick", true)]
        [Title("Thời gian thay đổi size")]
        private float _holdDuration = 0.2f;

        private Vector2 _originScale;
        private bool _setOriginal;
        #endregion

        private UnityAction _onDown, _onUp, _onHold;
        #endregion

        #region Functions

        /// <summary>
        /// Áp dụng kích thước cho button
        /// </summary>
        private void ApplyButtonSize()
        {
            if (string.IsNullOrEmpty(_btnWidthSize) || string.IsNullOrEmpty(_btnHightSize))
            {
                return;
            }

            var thisRect = GetComponent<RectTransform>();
            _currentPivot = thisRect.pivot;

            if (thisRect.anchorMax.x == thisRect.anchorMin.x && thisRect.anchorMax.y == thisRect.anchorMin.y)
            {
                SetPivot(GetComponent<RectTransform>(), new Vector2(thisRect.anchorMin.x, thisRect.anchorMin.y));
                var width = _buttonWidthSize.FirstOrDefault(x => x.Value == _btnWidthSize).Key;
                var high = _buttonHightSize.FirstOrDefault(x => x.Value == _btnHightSize).Key;
                GetComponent<RectTransform>().sizeDelta = new Vector2(width, high);
                SetPivot(GetComponent<RectTransform>(), _currentPivot);
            }
        }

        private void SetPivot(RectTransform rectTransform, Vector2 pivot)
        {
            if (rectTransform == null) return;

            Vector2 size = rectTransform.rect.size;
            Vector2 deltaPivot = rectTransform.pivot - pivot;
            Vector3 deltaPosition = new Vector3(deltaPivot.x * size.x, deltaPivot.y * size.y);
            rectTransform.pivot = pivot;
            rectTransform.localPosition -= deltaPosition;
        }

        private void ApplyTextSize()
        {
            if (_textButton == null)
                return;

            _textButton.fontSize = (int)_textSize;
        }
        #endregion

        #region Events
        public void RegEventOnDown(UnityAction action)
        {
            _onDown = action;
        }

        public void RegEventOnUp(UnityAction action)
        {
            _onUp = action;
        }

        public void RegEventOnHold(UnityAction action)
        {
            _onHold = action;
        }

        /// <summary>
        /// Thu nhỏ button khi tap
        /// </summary>
        /// <param name="data"></param>
        public void OnPointerDown(PointerEventData data)
        {
            _onDown?.Invoke();

            if (!_setOriginal)
            {
                _originScale = transform.localScale;
                _setOriginal = true;
            }

            if (_isChangeSizeOnClick)
                transform.DOScale(_originScale * _onDownScalePercent, _holdDuration).SetUpdate(true);
        }

        /// <summary>
        /// Trả về size cũ khi nhả
        /// </summary>
        /// <param name="data"></param>
        public void OnPointerUp(PointerEventData data)
        {
            _onUp?.Invoke();

            if (_isChangeSizeOnClick)
                transform.DOScale(_originScale, _holdDuration).SetUpdate(true);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            _onHold?.Invoke();
        }
        #endregion
    }
}