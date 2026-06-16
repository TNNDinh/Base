using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class AutoHideGameObject : MonoBehaviour
    {
        [SerializeField] [TabGroup("Cấu hình")] [Title("Delay time hide")] [Required]
        protected float _delayTime;

        [SerializeField] [TabGroup("Cấu hình")] [Title("Is realtime")] [Required]
        protected bool _isRealtime;

        [SerializeField] [TabGroup("Cấu hình")] [Title("Destroy game object")] [Required]
        protected bool _isDestroy;

        public float GetDelayTime() => _delayTime;

        private void OnEnable()
        {
            StartCoroutine(WaitForHideObject());
        }

        protected virtual IEnumerator WaitForHideObject()
        {
            if (_isRealtime)
                yield return new WaitForSecondsRealtime(_delayTime);
            else
                yield return new WaitForSeconds(_delayTime);

            if (_isDestroy)
            {
                Destroy(gameObject);
            }
            else
            {
                gameObject.SetActive(false);
            }
        }
    }
}