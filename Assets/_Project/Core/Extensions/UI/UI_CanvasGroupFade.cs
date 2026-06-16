using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace MergeTwo
{
    public class UI_CanvasGroupFade : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private float fadeDuration = 1f; 
        [SerializeField] private float targetAlpha = 0f;
        [SerializeField] private float initialAlpha = 1;
        private Coroutine fadeCoroutine;
        private bool isHolding;

        private void Start()
        {
            if (canvasGroup == null)
                canvasGroup = GetComponent<CanvasGroup>();

            //initialAlpha = canvasGroup.alpha;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isHolding = true;
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            fadeCoroutine = StartCoroutine(FadeAlpha());
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            isHolding = false;
            if (fadeCoroutine != null)
                StopCoroutine(fadeCoroutine);
            canvasGroup.alpha = initialAlpha; // Reset về alpha ban đầu khi thả
        }

        private IEnumerator FadeAlpha()
        {
            float elapsedTime = 0f;
            float startAlpha = canvasGroup.alpha;

            while (elapsedTime < fadeDuration && isHolding)
            {
                elapsedTime += Time.unscaledDeltaTime; // Sử dụng unscaledDeltaTime để bỏ qua timeScale
                float t = elapsedTime / fadeDuration;
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
                yield return null;
            }

            if (isHolding)
                canvasGroup.alpha = targetAlpha;
        }

        // Hàm để config thời gian giảm alpha từ bên ngoài
        public void SetFadeDuration(float duration)
        {
            fadeDuration = Mathf.Max(0.1f, duration); // Đảm bảo duration không nhỏ quá
        }
    }
}