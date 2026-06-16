using UnityEngine;

namespace BlackFace.Libraries.Modules.Pooling
{
    public class PoolingDataModel<T>
    {
        public GameObject GObject;
        public T Controller;
        public bool IsNewCreate;
    }
}