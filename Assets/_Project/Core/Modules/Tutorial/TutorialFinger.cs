using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Game.Runtime
{
    public enum Finger
    {
        Up = 0,
        Down = 1,
        Left = 2,
        Right = 3,
        Center = 4,
        Hold = 5,
        Click = 6
    }

    public class TutorialFinger : MonoBehaviour
    {
        [System.Serializable]
        public class FingerMotionConfig
        {
            [Tooltip("Khoảng cách finger di chuyển theo trục Y trong một chu kỳ anim. Giá trị âm sẽ đi xuống, dương sẽ đi lên.")]
            public float moveY = -100f;
            [Tooltip("Góc xoay Z của finger theo độ. Dùng để chỉnh hướng tay/ngón tay cho từng loại.")]
            public float rotationZ = 0f;
        }

        [System.Serializable]
        public class IdleAnimationConfig
        {
            [Tooltip("Bật/tắt alpha fade cho idle anim. Nếu tắt, idle anim sẽ bỏ qua Finger Fade config.")]
            public bool hasAlphaFade = true;
            [Tooltip("Thời gian thực hiện 1 lần move của idle anim.")]
            public float duration = 0.35f;
            [Tooltip("Kiểu easing của phần di chuyển trong idle anim.")]
            public Ease ease = Ease.InOutCubic;
            [Tooltip("Số lần lặp tween di chuyển bên trong 1 chu kỳ idle. Ví dụ LoopType.Yoyo và loopCount = 2 sẽ đi tới rồi quay về.")]
            public int loopCount = 2;
            [Tooltip("Kiểu lặp của tween di chuyển idle. Thường dùng Yoyo nếu muốn đi qua đi lại.")]
            public LoopType loopType = LoopType.Yoyo;
            [Tooltip("Thời gian chờ giữa 2 chu kỳ idle hoàn chỉnh sau khi fade out xong.")]
            public float restartDelay = 0f;
            [Tooltip("Bật thì idle anim chạy theo unscaled time, không bị ảnh hưởng bởi Time.timeScale.")]
            public bool useUnscaledTime = true;
        }

        [System.Serializable]
        public class DragAnimationConfig
        {
            [Tooltip("Bật/tắt alpha fade cho drag anim. Nếu tắt, drag anim sẽ bỏ qua Finger Fade config.")]
            public bool hasAlphaFade = true;
            [Tooltip("Thời gian thực hiện 1 lần kéo từ điểm bắt đầu đến điểm kết thúc.")]
            public float duration = 1f;
            [Tooltip("Kiểu easing của phần di chuyển trong drag anim.")]
            public Ease ease = Ease.InOutCubic;
            [Tooltip("Số lần lặp tween di chuyển bên trong 1 chu kỳ drag. Thường để 1, nếu tăng lên thì nó sẽ lặp trong cùng 1 lần hiện.")]
            public int loopCount = 1;
            [Tooltip("Kiểu lặp của tween di chuyển drag. Thường dùng Restart hoặc Yoyo tùy feel mong muốn.")]
            public LoopType loopType = LoopType.Restart;
            [Tooltip("Thời gian chờ trước khi bắt đầu lại chu kỳ drag tiếp theo sau khi fade out xong.")]
            public float restartDelay = 0.2f;
            [Tooltip("Bật thì drag anim chạy theo unscaled time, không bị ảnh hưởng bởi Time.timeScale.")]
            public bool useUnscaledTime = true;
        }

        [System.Serializable]
        public class FingerFadeConfig
        {
            [Tooltip("Bật/tắt phase fade. Nếu tắt, finger sẽ hiện ngay với visibleAlpha.")]
            public bool enabled = true;
            [Tooltip("Độ alpha trước khi bắt đầu fade in.")]
            [Range(0f, 1f)] public float beforeAlpha = 0f;
            [Tooltip("Độ alpha lúc finger đang hiện trong lúc chạy anim.")]
            [Range(0f, 1f)] public float visibleAlpha = 1f;
            [Tooltip("Độ alpha sau khi fade out xong.")]
            [Range(0f, 1f)] public float afterAlpha = 0f;
            [Tooltip("Thời gian fade in trước khi vào phần anim chính.")]
            public float fadeInDuration = 0.12f;
            [Tooltip("Kiểu easing của fade in.")]
            public Ease fadeInEase = Ease.Linear;
            [Tooltip("Thời gian fade out sau khi phần anim chính kết thúc.")]
            public float fadeOutDuration = 0.12f;
            [Tooltip("Kiểu easing của fade out.")]
            public Ease fadeOutEase = Ease.Linear;
        }

        [Tooltip("RectTransform của finger ở state Center.")]
        public RectTransform fingerCenter;
        [Tooltip("RectTransform của finger mặc định dùng cho các state idle thông thường.")]
        public RectTransform finger;
        [Tooltip("RectTransform của finger dùng cho drag/hold anim.")]
        public RectTransform fingerHold;
        [Tooltip("RectTransform của finger dùng cho state Click.")]
        public RectTransform fingerClick;
        public RectTransform rectTransform => (RectTransform)transform;
        [Tooltip("Loại finger hiện tại. Giá trị này quyết định motion config và visual được sử dụng.")]
        public Finger type = Finger.Up;

        [TabGroup("Feel", "Idle Anim"), HideLabel]
        [Tooltip("Cấu hình feel cho idle anim của finger.")]
        public IdleAnimationConfig idleAnimation = new IdleAnimationConfig();

        [TabGroup("Feel", "Drag Anim"), HideLabel]
        [Tooltip("Cấu hình feel cho drag anim của finger.")]
        public DragAnimationConfig dragAnimation = new DragAnimationConfig();

        [TabGroup("Feel", "Finger Fade"), HideLabel]
        [Tooltip("Cấu hình fade in/fade out của finger.")]
        public FingerFadeConfig fadeConfig = new FingerFadeConfig();

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config cho finger type Up.")]
        public FingerMotionConfig upConfig = new FingerMotionConfig()
        {
            moveY = -150f,
            rotationZ = 210f
        };

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config cho finger type Down.")]
        public FingerMotionConfig downConfig = new FingerMotionConfig()
        {
            moveY = -30f,
            rotationZ = 0f
        };

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config cho finger type Click.")]
        public FingerMotionConfig clickConfig = new FingerMotionConfig()
        {
            moveY = 0f,
            rotationZ = 0f
        };

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config cho finger type Center.")]
        public FingerMotionConfig centerConfig = new FingerMotionConfig()
        {
            moveY = -150f,
            rotationZ = 0f
        };

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config cho finger type Hold.")]
        public FingerMotionConfig holdConfig = new FingerMotionConfig()
        {
            moveY = -150f,
            rotationZ = 0f
        };

        [TabGroup("Feel", "Per Finger Motion")]
        [Tooltip("Motion config mặc định cho các type còn lại như Left/Right nếu chưa có config riêng.")]
        public FingerMotionConfig defaultConfig = new FingerMotionConfig()
        {
            moveY = -100f,
            rotationZ = 0f
        };

        private Tween tween;
        private float moveY;
        private Transform target;
        private Canvas overviewCanvas;
        private Canvas targetCanvas;
        private Camera dstCam = null;
        private Camera srcCam = null;

        private Tween tweenDrag;
        private Tween tweenDragDelay;
        private Transform dragTarget1;
        private Transform dragTarget2;
        private TutorialContainer.PosType dragPosType;

        public async void SetData(RectTransform rect2, Finger type)
        {
            HideFinger();
            tween?.Kill();
            tween = null;
            if (tweenDrag != null)
            {
                tweenDrag.Kill();
                tweenDrag = null;
            }
            tweenDragDelay?.Kill();
            tweenDragDelay = null;

            this.type = type;
            this.target = rect2;
            UpdateData();

            var parent = TutorialContainer.GetRoot(); // Canvas đích (overview)
            if (parent == null)
            {
                Debug.LogError("❌ TutorialContainer.GetRoot() trả về null!");
                return;
            }

            overviewCanvas = GetComponentInParent<Canvas>();
            targetCanvas = rect2.GetComponentInParent<Canvas>();

            if (overviewCanvas == null || targetCanvas == null)
            {
                Debug.LogError("❌ Một trong hai canvas bị null!");
                return;
            }

            // ✅ Lấy camera đúng với từng loại Canvas
            srcCam = null;
            dstCam = null;

            if (targetCanvas.renderMode == RenderMode.ScreenSpaceCamera ||
                targetCanvas.renderMode == RenderMode.WorldSpace)
                srcCam = targetCanvas.worldCamera;

            if (overviewCanvas.renderMode == RenderMode.ScreenSpaceCamera ||
                overviewCanvas.renderMode == RenderMode.WorldSpace)
                dstCam = overviewCanvas.worldCamera;

            // Nếu canvas là Overlay → không cần camera
            if (srcCam == null && targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                srcCam = null;
            if (dstCam == null && overviewCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
                dstCam = null;

            UpdatePosition();

            // ✅ Đặt rectTransform vào canvas đích
            rectTransform.SetParent(parent.GetChild(0), false);
            rectTransform.localScale = Vector3.one;
            // rectTransform.anchoredPosition = Vector2.zero;
            // rectTransform.anchoredPosition = localPoint;
            rectTransform.sizeDelta = rect2.sizeDelta;
            rectTransform.anchorMin = rectTransform.anchorMax = rectTransform.pivot = new Vector2(0.5f, 0.5f);
            finger.localPosition = Vector3.zero;
            gameObject.SetActive(true);
            await UniTask.Delay(16);
            Run();
        }

        private void LateUpdate()
        {
            if (target != null && target.gameObject.activeInHierarchy)
            {
                UpdatePosition();
            }
        }

        private void UpdatePosition()
        {
            if (target == null || overviewCanvas == null) return;

            RectTransform rect2 = target as RectTransform;
            if (rect2 == null) return;

            // ✅ Lấy world position của rect2 (giữa khung)
            Vector3 worldPos = rect2.TransformPoint(rect2.rect.center);

            // ✅ Convert world → screen → local cho canvas đích
            Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(srcCam, worldPos);
            Vector2 localPoint;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                overviewCanvas.transform as RectTransform,
                screenPos,
                dstCam,
                out localPoint
            );

            rectTransform.anchoredPosition = localPoint;
        }

        [Button]
        private void Run()
        {
            tween?.Kill();
            tween = null;

            if (type == Finger.Hold)
            {
                HideFinger();
                return;
            }

            RectTransform activeFinger = GetIdleTarget();
            CanvasGroup activeCanvasGroup = GetOrCreateCanvasGroup(activeFinger);

            fingerClick.gameObject.SetActive(type == Finger.Click);
            fingerHold.gameObject.SetActive(false);
            fingerCenter.gameObject.SetActive(type == Finger.Center);
            finger.gameObject.SetActive(type != Finger.Center && type != Finger.Click);

            Vector3 startLocalPosition = Vector3.zero;
            activeFinger.localPosition = startLocalPosition;
            ApplyBeforeFadeState(activeCanvasGroup, idleAnimation.hasAlphaFade);

            Sequence sequence = DOTween.Sequence().SetUpdate(idleAnimation.useUnscaledTime);
            sequence.AppendCallback(() =>
            {
                activeFinger.localPosition = startLocalPosition;
                ApplyBeforeFadeState(activeCanvasGroup, idleAnimation.hasAlphaFade);
            });
            AppendFadeIn(sequence, activeCanvasGroup, idleAnimation.hasAlphaFade);
            sequence.Append(
                activeFinger.DOLocalMoveY(moveY, idleAnimation.duration)
                    .SetEase(idleAnimation.ease)
                    .SetLoops(Mathf.Max(1, idleAnimation.loopCount), idleAnimation.loopType)
            );
            AppendFadeOut(sequence, activeCanvasGroup, idleAnimation.hasAlphaFade);
            if (idleAnimation.restartDelay > 0f)
            {
                sequence.AppendInterval(idleAnimation.restartDelay);
            }

            tween = sequence
                .SetLoops(-1, LoopType.Restart)
                .SetUpdate(idleAnimation.useUnscaledTime);
        }

        private void HideFinger()
        {
            fingerCenter.gameObject.SetActive(false);
            finger.gameObject.SetActive(false);
            fingerHold.gameObject.SetActive(false);
            fingerClick.gameObject.SetActive(false);
        }

        [Button]
        private void UpdateData()
        {
            FingerMotionConfig config = GetMotionConfig(type);
            moveY = config.moveY;
            transform.eulerAngles = new Vector3(0, 0, config.rotationZ);
        }

        private FingerMotionConfig GetMotionConfig(Finger fingerType)
        {
            switch (fingerType)
            {
                case Finger.Down:
                    return downConfig;
                case Finger.Up:
                    return upConfig;
                case Finger.Click:
                    return clickConfig;
                case Finger.Center:
                    return centerConfig;
                case Finger.Hold:
                    return holdConfig;
                default:
                    return defaultConfig;
            }
        }

        private void OnDisable()
        {
            tween?.Kill();
            tween = null;

            tweenDrag?.Kill();
            tweenDrag = null;
            tweenDragDelay?.Kill();
            tweenDragDelay = null;
            dragTarget1 = null;
            dragTarget2 = null;
            fingerHold.gameObject.SetActive(false);
        }

        public void DoAnimDrag(Transform target1, Transform target2,
            TutorialContainer.PosType posType = TutorialContainer.PosType.UI)
        {
            if (tweenDrag != null)
            {
                tweenDrag.Kill();
                tweenDrag = null;
            }
            tweenDragDelay?.Kill();
            tweenDragDelay = null;
            tween?.Kill();
            tween = null;

            // Clear click-finger target so LateUpdate stops moving the parent
            target = null;

            dragTarget1 = target1;
            dragTarget2 = target2;
            dragPosType = posType;

            type = Finger.Hold;
            Run();
            UpdateData();
            gameObject.SetActive(true);

            // Delay 1 frame so Canvas layout recalculates before reading target positions
            // fingerHold stays hidden until RunDragAnim sets the correct position
            tweenDragDelay = DOVirtual.DelayedCall(0f, RunDragAnim, dragAnimation.useUnscaledTime);
        }

        private void RunDragAnim()
        {
            if (dragTarget1 == null || dragTarget2 == null) return;

            Vector3 from = Vector3.zero;
            Vector3 to = Vector3.zero;

            if (dragPosType == TutorialContainer.PosType.UI)
            {
                from = dragTarget1.position;
                to = dragTarget2.position;
            }
            else
            {
                from = Camera.main.WorldToViewportPoint(dragTarget1.position);
                from.x *= Screen.width;
                from.y *= Screen.height;

                to = Camera.main.WorldToViewportPoint(dragTarget2.position);
                to.x *= Screen.width;
                to.y *= Screen.height;
            }

            fingerHold.transform.position = from;
            fingerHold.gameObject.SetActive(true);
            CanvasGroup holdCanvasGroup = GetOrCreateCanvasGroup(fingerHold);
            ApplyBeforeFadeState(holdCanvasGroup, dragAnimation.hasAlphaFade);

            Sequence sequence = DOTween.Sequence().SetUpdate(dragAnimation.useUnscaledTime);
            sequence.AppendCallback(() =>
            {
                fingerHold.transform.position = from;
                ApplyBeforeFadeState(holdCanvasGroup, dragAnimation.hasAlphaFade);
            });
            AppendFadeIn(sequence, holdCanvasGroup, dragAnimation.hasAlphaFade);
            sequence.Append(
                fingerHold.DOMove(to, dragAnimation.duration)
                    .SetEase(dragAnimation.ease)
                    .SetLoops(Mathf.Max(1, dragAnimation.loopCount), dragAnimation.loopType)
            );
            AppendFadeOut(sequence, holdCanvasGroup, dragAnimation.hasAlphaFade);
            tweenDrag = sequence
                .SetUpdate(dragAnimation.useUnscaledTime)
                .OnComplete(() =>
                {
                    fingerHold.gameObject.SetActive(false);
                    tweenDragDelay = DOVirtual.DelayedCall(
                        dragAnimation.restartDelay,
                        RunDragAnim,
                        dragAnimation.useUnscaledTime
                    );
                });
        }

        public void DisableDoAnimDrag()
        {
            if (tweenDrag != null)
            {
                tweenDrag.Kill();
                tweenDrag = null;
            }
            tweenDragDelay?.Kill();
            tweenDragDelay = null;
            dragTarget1 = null;
            dragTarget2 = null;
            fingerHold.gameObject.SetActive(false);
        }

        private RectTransform GetIdleTarget()
        {
            if (type == Finger.Center)
            {
                return fingerCenter;
            }

            if (type == Finger.Click)
            {
                return fingerClick;
            }

            return finger;
        }

        private CanvasGroup GetOrCreateCanvasGroup(RectTransform targetRect)
        {
            CanvasGroup canvasGroup = targetRect.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = targetRect.gameObject.AddComponent<CanvasGroup>();
            }

            return canvasGroup;
        }

        private void ApplyBeforeFadeState(CanvasGroup canvasGroup, bool hasAlphaFade = true)
        {
            bool shouldFade = fadeConfig.enabled && hasAlphaFade;
            canvasGroup.alpha = shouldFade ? fadeConfig.beforeAlpha : fadeConfig.visibleAlpha;
        }

        private void AppendFadeIn(Sequence sequence, CanvasGroup canvasGroup, bool hasAlphaFade = true)
        {
            bool shouldFade = fadeConfig.enabled && hasAlphaFade;
            if (!shouldFade)
            {
                canvasGroup.alpha = fadeConfig.visibleAlpha;
                return;
            }

            if (fadeConfig.fadeInDuration <= 0f)
            {
                sequence.AppendCallback(() => canvasGroup.alpha = fadeConfig.visibleAlpha);
                return;
            }

            sequence.Append(
                canvasGroup.DOFade(fadeConfig.visibleAlpha, fadeConfig.fadeInDuration)
                    .SetEase(fadeConfig.fadeInEase)
            );
        }

        private void AppendFadeOut(Sequence sequence, CanvasGroup canvasGroup, bool hasAlphaFade = true)
        {
            bool shouldFade = fadeConfig.enabled && hasAlphaFade;
            if (!shouldFade)
            {
                canvasGroup.alpha = fadeConfig.visibleAlpha;
                return;
            }

            if (fadeConfig.fadeOutDuration <= 0f)
            {
                sequence.AppendCallback(() => canvasGroup.alpha = fadeConfig.afterAlpha);
                return;
            }

            sequence.Append(
                canvasGroup.DOFade(fadeConfig.afterAlpha, fadeConfig.fadeOutDuration)
                    .SetEase(fadeConfig.fadeOutEase)
            );
        }
    }
}
