using BlackFace.Libraries.Modules.Pooling;
using System;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Modules.PoolingModule
{
    public class PoolingComponent : MonoBehaviour, IPoolingModule
    {
        public Action ReturnPool { get; set; }
        public Action Remove { get; set; }

        private void OnDisable()
        {
            ReturnPool?.Invoke();
        }

        private void OnDestroy()
        {
            Remove?.Invoke();
        }
    }
} 