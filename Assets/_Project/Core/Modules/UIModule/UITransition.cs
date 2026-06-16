using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;
using UnityScreenNavigator.Runtime.Core.Shared;

namespace BlackFace.Libraries.Modules.UIModule
{
    public class UITransition : MonoBehaviour
    {
        [Title("Transition Animation")]
        [SerializeField]
        [Tooltip("ScriptableObject animation khi mở. Nếu null sẽ dùng DOTween mặc định.")]
        private TransitionAnimationObject _animIn;

        [SerializeField]
        [Tooltip("ScriptableObject animation khi đóng. Nếu null sẽ dùng DOTween mặc định.")]
        private TransitionAnimationObject _animOut;

        private List<Coroutine> _animCoroutines = new List<Coroutine>();
        private Sequence _openSequence;

        public void PlayOpen(Transform mainUI, Image background, CanvasGroup canvasGroup, float backgroundAlpha, Action onComplete)
        {
            if (_animIn != null)
            {
                StopAllAnimCoroutines();
                background?.DOKill();

                //AnhNT fix: dùng startedCount thay childCount tránh onComplete ko gọi khi một số child ko có RectTransform
                var startedCount = 0;
                var completedCount = 0;
                var childCount = transform.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    var child = transform.GetChild(i);
                    var rect = child as RectTransform ?? child.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        startedCount++;
                        bool alphaOnly = (i == 0);
                        _animCoroutines.Add(StartCoroutine(RunAnimation(_animIn, rect, alphaOnly, () =>
                        {
                            completedCount++;
                            if (completedCount >= startedCount)
                                onComplete?.Invoke();
                        })));
                    }
                }
                if (startedCount == 0) onComplete?.Invoke();
            }
            else
            {
                _openSequence?.Kill();
                mainUI.DOKill();
                _openSequence = DOTween.Sequence();

                mainUI.localScale = new Vector3(
                    DataManager.GameFeelConfig._scaleStart,
                    DataManager.GameFeelConfig._scaleStart,
                    DataManager.GameFeelConfig._scaleStart);

                if (background != null)
                {
                    var bgColor = background.color;
                    bgColor.a = 0;
                    background.color = bgColor;
                }

                if (canvasGroup != null)
                    canvasGroup.alpha = DataManager.GameFeelConfig._fadeStart;

                _openSequence.Append(mainUI.DOScale(
                        DataManager.GameFeelConfig._scaleEnd,
                        DataManager.GameFeelConfig._scaleOpenTime)
                    .SetEase(DataManager.GameFeelConfig._openTween));

                if (background != null)
                    _openSequence.Join(background.DOFade(backgroundAlpha, 0.3f));

                if (canvasGroup != null)
                    _openSequence.Join(canvasGroup.DOFade(
                        DataManager.GameFeelConfig._fadeEnd,
                        DataManager.GameFeelConfig._fadeOpenDuration));

                _openSequence.OnComplete(() => onComplete?.Invoke());
                _openSequence.SetUpdate(true);
                _openSequence.Play();
            }
        }

        public void PlayClose(Transform mainUI, Image background, CanvasGroup canvasGroup, Action onComplete)
        {
            if (_animOut != null)
            {
                StopAllAnimCoroutines();
                background?.DOKill();

                //AnhNT fix: cũng như trên
                var startedCount = 0;
                var completedCount = 0;
                var childCount = transform.childCount;
                for (int i = 0; i < childCount; i++)
                {
                    var child = transform.GetChild(i);
                    var rect = child as RectTransform ?? child.GetComponent<RectTransform>();
                    if (rect != null)
                    {
                        startedCount++;
                        bool alphaOnly = i == 0;
                        _animCoroutines.Add(StartCoroutine(RunAnimation(_animOut, rect, alphaOnly, () =>
                        {
                            completedCount++;
                            if (completedCount >= startedCount)
                                onComplete?.Invoke();
                        })));
                    }
                }
                if (startedCount == 0) onComplete?.Invoke();
            }
            else
            {
                //AnhNT fix: stop open coroutines trước khi chạy close để tránh race condition khi gọi CloseMe lúc open animation (_animIn != null) vẫn đang chạy
                StopAllAnimCoroutines();
                _openSequence?.Kill();
                mainUI.DOKill();

                //AnhNT fix: chuyển OnComplete sang mainUI.DOScale thay vì background?.DOFade tránh onComplete ko gọi khi background == null
                canvasGroup?.DOFade(DataManager.GameFeelConfig._fadeStart, DataManager.GameFeelConfig._fadeCloseDuration).SetUpdate(true);
                background?.DOFade(DataManager.GameFeelConfig._fadeStart, DataManager.GameFeelConfig._fadeCloseDuration).SetUpdate(true);
                mainUI.DOScale(DataManager.GameFeelConfig._scaleStart, DataManager.GameFeelConfig._scaleCloseTime)
                    .SetEase(DataManager.GameFeelConfig._closeTween)
                    .SetUpdate(true)
                    .OnComplete(() => onComplete?.Invoke());
            }
        }

        public void Kill()
        {
            _openSequence?.Kill();
            StopAllAnimCoroutines();
        }

        private void StopAllAnimCoroutines()
        {
            foreach (var coroutine in _animCoroutines)
            {
                if (coroutine != null) StopCoroutine(coroutine);
            }
            _animCoroutines.Clear();
        }

        private IEnumerator RunAnimation(TransitionAnimationObject anim, Transform mainUI, bool alphaOnly, Action onComplete)
        {
            var animInstance = Instantiate(anim);
            var rectTransform = mainUI as RectTransform ?? mainUI.GetComponent<RectTransform>();

            if (rectTransform == null)
            {
                onComplete?.Invoke();
                yield break;
            }

            var originalPos = rectTransform.anchoredPosition;
            var originalScale = rectTransform.localScale;

            ((ITransitionAnimation)animInstance).Setup(rectTransform);

            var duration = animInstance.Duration;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                //AnhNT fix: rectTransform có thể bị destroy trong lúc anim chạy, thoát sớm và vẫn gọi onComplete để chain destroy không bị kẹt
                if (rectTransform == null)
                {
                    Destroy(animInstance);
                    onComplete?.Invoke();
                    yield break;
                }
                elapsed += Time.unscaledDeltaTime;
                animInstance.SetTime(elapsed);
                if (alphaOnly)
                {
                    rectTransform.anchoredPosition = originalPos;
                    rectTransform.localScale = originalScale;
                }
                yield return null;
            }

            if (rectTransform != null)
            {
                animInstance.SetTime(duration);
                if (alphaOnly)
                {
                    rectTransform.anchoredPosition = originalPos;
                    rectTransform.localScale = originalScale;
                }
            }
            Destroy(animInstance);
            onComplete?.Invoke();
        }
    }
}
