using System;

namespace Assets.Scripts._4.CORE.Frameworks
{
    [Serializable]
    public class SingletonNormal<T>
    {
        private static readonly Lazy<T> _lazy = new Lazy<T>(() => (T)Activator.CreateInstance(typeof(T)));
        public static T Instance => _lazy.Value;
    }
}