using System.Linq;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class ClearTrailRedererWhenDisable : MonoBehaviour
    {
        public TrailRenderer[] _trails;

        private void Awake()
        {
            if (_trails != null)
                _trails = _trails?.Where(x => x != null).ToArray();
        }

        private void OnDisable()
        {
            foreach (var t in _trails)
            {
                t.Clear();
            }
        }
    }
}