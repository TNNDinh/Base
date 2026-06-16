using System;
using DG.Tweening;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Runtime
{
    public class TutorialFocus : MonoBehaviour
    {
        // public Image[] bgDarked;

        public RectTransform myRect;
        public RectTransform fakeRect;
        public Image mask;
        public Image bg;
        public Sprite defaultMask;
        private RectTransform target;

        public void OnEnable()
        {
            EventManager.StartListening(nameof(EventName.ClickOutSide), ShowVfx);
        }

        public void OnDisable()
        {
            bg.color = new Color(0, 0, 0, 0);
            EventManager.StopListening(nameof(EventName.ClickOutSide), ShowVfx);
            target = null;
        }

        private void LateUpdate()
        {
            if (target != null && target.gameObject.activeInHierarchy)
            {
                myRect.position = target.position;
            }
        }

        private void ShowVfx()
        {
            myRect.DOScale(Vector3.one * 1.05f, 0.05f).SetUpdate(true).OnComplete(() =>
            {
                myRect.DOScale(Vector3.one * 0.95f, 0.2f).SetUpdate(true).OnComplete(() =>
                {
                    myRect.DOScale(Vector3.one, 0.1f).SetUpdate(true);
                });
            });
        }

        public async void UpdatePosition(RectTransform target, bool isOpenDark = true, float scale = 1,
            Sprite image = null, bool changeParent = false, bool canRaycastAndDeactive = false)
        {
            this.target = target;
            if (image != null)
            {
                mask.sprite = image;
            }
            else
            {
                mask.sprite = defaultMask;
            }
            bg.raycastTarget = canRaycastAndDeactive;
            if (!canRaycastAndDeactive)
            {
                OpenOrHideBgDark(isOpenDark);
                FadeIn();
            }
            else
            {
                OpenOrHideBgDark(true);
                var alpha = isOpenDark ? 1f : 0f;
                bg.color = new Color(0, 0, 0, alpha);
            }

            TutorialContainer.ChangeRect(myRect, target, scale, changeParent);
            EventManager.EmitEventData(nameof(EventName.FocusTutorial), target);
        }

        public async void OpenOrHideBgDark(bool isOpen = true)
        {
            bg.gameObject.SetActive(isOpen);
            // var alpha = isOpen ? 1f : 0f;
            // bg.color = new Color(0, 0, 0, alpha);
        }

        public async void UpdatePositionDefault()
        {
            myRect.position = Vector3.zero;
        }

        private async void FadeIn()
        {
            bg.DOColor(new Color(0, 0, 0, 200f / 255), 0.1f).SetUpdate(true);
            gameObject.SetActive(true);
        }

        public async void FadeOutAndHide(Action callback)
        {
            bg.DOFade(0, 0.2f);
            callback?.Invoke();
        }
    }
}