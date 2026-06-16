using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Modules.UI
{
    public class DragDropController : MonoBehaviour, IPointerDownHandler, IBeginDragHandler, IEndDragHandler, IDragHandler
    {
        private RectTransform _thisRect;
        private Image _thisImage;
        private Vector3 _originalPos;
        private Action _onBeginDrag;
        private Action _onEndDrag;
        public Canvas _thisCanvas;

        private void Awake()
        {
            _thisRect = GetComponent<RectTransform>();
            _thisImage = GetComponent<Image>();
        }

        private void OnEnable()
        {
            _originalPos = _thisRect.anchoredPosition;
        }

        public void SetCanvas(Canvas canvas)
        {
            _thisCanvas = canvas;
        }

        /// <summary>
        /// Đăng ký sự kiện bắt đầu kéo
        /// </summary>
        /// <param name="onReset"></param>
        public void RegisterOnBeginDrag(Action onReset)
        {
            _onBeginDrag += onReset;
        }

        /// <summary>
        /// Đăng ký sự kiện bắt đầu kéo
        /// </summary>
        /// <param name="onReset"></param>
        public void RegisterOnEndDrag(Action action)
        {
            _onEndDrag -= action;
            _onEndDrag += action;
        }

        public void OnDrag(PointerEventData eventData)
        {
            _thisRect.anchoredPosition += eventData.delta / _thisCanvas.scaleFactor;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            _thisImage.raycastTarget = true;
            _onEndDrag?.Invoke();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
        }

        void IBeginDragHandler.OnBeginDrag(PointerEventData eventData)
        {
            _thisImage.raycastTarget = false;
            _onBeginDrag?.Invoke();
        }
    }
}
