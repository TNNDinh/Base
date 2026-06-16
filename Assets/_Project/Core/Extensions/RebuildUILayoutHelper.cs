using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts._4.CORE.Extensions
{
    /// <summary>
    /// Làm mới lại layout khi sử dụng content fitter....
    /// </summary>
    public class RebuildUILayoutHelper : MonoBehaviour
    {
        public void RebuildLayout()
        {
            StartCoroutine(WaitOneFrameThenRebuild());
        }

        private IEnumerator WaitOneFrameThenRebuild()
        {
            yield return new WaitForEndOfFrame();
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)transform);
        }
    }
}
