using System;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Frameworks
{
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        private static readonly object _lock = new();
        private static bool _isShuttingDown;

        public static T Instance
        {
            get
            {
                if (!Application.isPlaying)
                {
                    // Always allow editor lookups and never auto-create singleton outside Play Mode.
                    _isShuttingDown = false;
                }
                else if (_isShuttingDown && _instance == null)
                {
                    // Handle Enter Play Mode Options (Domain Reload disabled).
                    _isShuttingDown = false;
                }

                if (_isShuttingDown)
                {
                    return null;
                }

                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = (T)FindObjectOfType(typeof(T));

                        if (FindObjectsOfType(typeof(T)).Length > 1)
                        {
                            return _instance;
                        }

                        if (_instance == null)
                        {
                            if (!Application.isPlaying)
                            {
                                return null;
                            }

                            GameObject singleton = new GameObject();
                            _instance = singleton.AddComponent(GetTypes()) as T;
                            singleton.name = "(singleton)" + typeof(T).ToString();
                            DontDestroyOnLoad(singleton);
                        }
                    }

                    return _instance;
                }

            }
        }

        private static Type GetTypes()
        {
            return typeof(T);
        }

        protected virtual void OnApplicationQuit()
        {
            _isShuttingDown = true;
            _instance = null;
        }

        protected virtual void OnDestroy()
        {
            if (_instance != null && _instance.gameObject == gameObject)
            {
                _instance = null;
            }
        }

        public void Init()
        {
            
        }
    }
}
