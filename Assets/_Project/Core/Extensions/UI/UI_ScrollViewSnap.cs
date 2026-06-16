using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class UI_ScrollViewSnap : MonoBehaviour, IPointerDownHandler, IPointerExitHandler
    {
        #region Fields
        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Loại scroll view")]
        private ScrollRect _scrollRect;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Loại scroll view")]
        private ScrollViewTypes _scrollType;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Scale item giữa")]
        private float _mainScale;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Scale item bên ngoài")]
        private float _subScale;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Khoảng cách giữ scale của item giữa")]
        private float _mainSpace;

        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Khoảng cách scale tăng giảm")]
        private float _subSpace;

        private HorizontalLayoutGroup _horizontalLayout;
        private VerticalLayoutGroup _verticalLayout;

        private enum ScrollViewTypes
        {
            Horizontal,
            Vertical,
        }

        private RectTransform _contentRectTransform;
        private RectTransform _itemRectTransform;

        private List<Transform> _listItems;

        /// <summary>
        /// Vị trí các item
        /// </summary>
        private List<float> _pointsItems;
        private List<float> _pointsContent;

        /// <summary>
        /// Có nhấn giữ scroll ko
        /// </summary>
        private bool _isHold;

        /// <summary>
        /// Có đang snap ko
        /// </summary>
        private bool _isSnaping;


        #endregion

        #region Initialize
        private void Awake()
        {
            _scrollRect.onValueChanged.AddListener(ListenerMethod);
            _contentRectTransform = GetComponent<RectTransform>();
            switch (_scrollType)
            {
                case ScrollViewTypes.Horizontal:
                    _horizontalLayout = GetComponent<HorizontalLayoutGroup>();
                    break;
                case ScrollViewTypes.Vertical:
                    _verticalLayout = GetComponent<VerticalLayoutGroup>();
                    break;
            }
        }

        public void ListenerMethod(Vector2 value)
        {
            //UpdateItemsScale();

            if (_isHold)
                return;

            if (_isSnaping)
                return;

            var count = _pointsContent.Count();
            float pointResult = 0f;

            if (Math.Abs(_scrollType == ScrollViewTypes.Horizontal ? _scrollRect.velocity.x : _scrollRect.velocity.y) < 200f)
            {
                if (_scrollType == ScrollViewTypes.Horizontal)
                {
                    if (_contentRectTransform.localPosition.x > 0 || _contentRectTransform.localPosition.x < _pointsContent[count - 1])
                    {
                        return;
                    }
                }

                for (var i = 0; i < count - 1; i++)
                {
                    if (_pointsContent[i] > _contentRectTransform.localPosition.x && _contentRectTransform.localPosition.x > _pointsContent[i + 1])
                    {
                        _scrollRect.velocity = Vector2.zero;
                        pointResult = Math.Abs(_contentRectTransform.localPosition.x) - Math.Abs(_pointsContent[i]) <= Math.Abs(_pointsContent[i + 1]) - Math.Abs(_contentRectTransform.localPosition.x) ? _pointsContent[i] : _pointsContent[i + 1];
                        transform.DOLocalMoveX(pointResult, .2f).SetUpdate(true);
                        _isSnaping = true;
                        return;
                    }
                }
            }
        }

        private void UpdateItemsScale()
        {
            var count = _pointsContent.Count;

            for (var i = 0; i < count; i++)
            {
                var fitPoint = Mathf.Abs(_pointsContent[i]) + (_scrollType == ScrollViewTypes.Horizontal
                    ? _itemRectTransform.sizeDelta.x + _horizontalLayout.spacing
                    : _itemRectTransform.sizeDelta.y + _verticalLayout.spacing);
                if (Mathf.Abs(_pointsContent[i] - _contentRectTransform.localPosition.x) <= _mainSpace / 2)
                {
                    _listItems[i].localScale = new Vector3(_mainScale, _mainScale);
                }
                else
                {
                    var scale = _subScale + Mathf.Abs((_pointsContent[i] -
                                                     (_contentRectTransform.localPosition.x - _mainSpace / 2 - _subSpace))) /
                                (_mainScale - _subScale);
                    _listItems[i].localScale = new Vector3(scale, scale);
                }
            }
        }

        private void OnEnable()
        {
            InitPointItems();
        }

        /// <summary>
        /// Khởi tạo vị trí các items
        /// </summary>
        private void InitPointItems()
        {
            var childObject = transform.GetChild(0);
            if (childObject == null)
                return;

            _itemRectTransform = childObject.GetComponent<RectTransform>();

            _listItems = new List<Transform>();
            _pointsItems = new List<float>();
            _pointsContent = new List<float>();
            switch (_scrollType)
            {
                case ScrollViewTypes.Horizontal:
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        _pointsItems.Add((_horizontalLayout.padding.left + _itemRectTransform.sizeDelta.x / 2) + (i * (_itemRectTransform.sizeDelta.x + _horizontalLayout.spacing)));
                        _pointsContent.Add(i * -(_itemRectTransform.sizeDelta.x + _horizontalLayout.spacing));
                    }
                    break;
                case ScrollViewTypes.Vertical:
                    for (int i = 0; i < transform.childCount; i++)
                    {
                        _pointsItems.Add((_verticalLayout.padding.left + _itemRectTransform.sizeDelta.y / 2) + (i * (_itemRectTransform.sizeDelta.y + _verticalLayout.spacing)));
                        _pointsContent.Add(i * -(_itemRectTransform.sizeDelta.y + _verticalLayout.spacing));
                    }
                    break;
            }

            foreach (Transform tran in transform)
            {
                _listItems.Add(tran);
            }
        }
        #endregion

        #region Events
        /// <summary>
        /// Thu nhỏ button khi tap
        /// </summary>
        /// <param name="data"></param>
        public void OnPointerDown(PointerEventData data)
        {
            _isSnaping = false;
            _isHold = true;
        }
        public void OnPointerExit(PointerEventData eventData)
        {
            _isHold = false;
        }
        #endregion
    }
}