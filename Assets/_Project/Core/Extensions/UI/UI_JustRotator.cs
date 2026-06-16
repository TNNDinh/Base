using DG.Tweening;
using UnityEngine;

namespace Assets.Scripts._4.CORE.UIModule
{
    public class UI_JustRotator : MonoBehaviour
    {
        public bool canRotate = true;
        public bool isRealTime = true;
        public float rotateSpeed = 10f;

        private void OnEnable()
        {
            transform.DORotate(new Vector3(0, 0, rotateSpeed < 0 ? -360 : 360), 1f / Mathf.Abs(rotateSpeed), RotateMode.FastBeyond360)
      .SetRelative()
      .SetLoops(-1, LoopType.Restart)
      .SetEase(Ease.Linear).SetUpdate(isRealTime);
        }

        public void SetRotateSpeed(float speed)
        {
            rotateSpeed = speed;
        }

        private void OnDisable()
        {
            transform.DOKill();
        }
    }
}