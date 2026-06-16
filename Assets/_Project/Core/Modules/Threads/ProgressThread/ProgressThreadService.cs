using System;
using System.Collections.Generic;
using UnityEngine;

namespace Game.Runtime
{
    public enum TimeType
    {
        Cooldown = 1,
    }

    public static class ThreadService
    {
#if UNITY_EDITOR
        public static List<ProgressThread> threads;
#endif
        private static ProgressThread GetNewProgressThread()
        {
            var progressThread = new ProgressThread();
#if UNITY_EDITOR
            threads ??= new List<ProgressThread>();
            threads.Add(progressThread);
#endif
            return progressThread;
        }

        // Cho phép loop thread trong battle
        public static ProgressThread TimerInBattle(this ProgressThread thread, float interval, string source = "",
            ThreadType threadType = ThreadType.ChangeTimeScale,
            long startTime = -1, long endTime = -1)
        {
            if (thread != null)
            {
                thread.Dispose();
                thread = null;
            }

            thread = GetNewProgressThread();
            thread.LoadConfig(0, interval, source, true, threadType, startTime, endTime);
            return thread;
        }

        // Chạy đến 1 mốc thời gian thì dừng lại trong battle
        public static ProgressThread IntervalInBattle(this ProgressThread thread, float rangeTime, string source = "",
            ThreadType threadType = ThreadType.ChangeTimeScale,
            long startTime = -1, long endTime = -1)
        {
            if (thread != null)
            {
                thread.Dispose();
                thread = null;
            }

            thread = GetNewProgressThread();
            thread.LoadConfig(0, rangeTime, source, true, threadType, startTime, endTime);
            thread.CallBackForLoop = thread._ThreadRestartForService;
            return thread;
        }

        // Cho phép loop thread
        public static ProgressThread Timer(this ProgressThread thread, float interval, string source = "",
            ThreadType threadType = ThreadType.ChangeTimeScale,
            long startTime = -1, long endTime = -1)
        {
            if (thread != null)
            {
                thread.Dispose();
                thread = null;
            }

            thread = GetNewProgressThread();
            thread.LoadConfig(0, interval, source, false, threadType, startTime, endTime);
            return thread;
        }

        // Chạy đến 1 mốc thời gian thì dừng lại
        public static ProgressThread Interval(this ProgressThread thread, float rangeTime, string source = "",
            ThreadType threadType = ThreadType.ChangeTimeScale,
            long startTime = -1, long endTime = -1)
        {
            if (thread != null)
            {
                thread.Dispose();
                thread = null;
            }

            thread = GetNewProgressThread();
            thread.LoadConfig(0, rangeTime, source, false, threadType, startTime, endTime);
            thread.CallBackForLoop = thread._ThreadRestartForService;
            return thread;
        }

        // Register callback
        public static ProgressThread Subscribe(this ProgressThread thread, Action callBack)
        {
            if (thread == null) return null;
            thread.CallBack = () =>
            {
                thread?.Stop();
                callBack?.Invoke();
            };

            return thread;
        }

        public static ProgressThread Subscribe(Action callBack)
        {
            var thread = new ProgressThread();
            thread.CallBack = () =>
            {
                thread?.Stop();
                callBack?.Invoke();
            };

            return thread;
        }


        // Register callback perframe
        public static ProgressThread SubscribePerFrame(this ProgressThread thread, Action callBackPerFrame)
        {
            if (thread == null) return null;
            thread.CallBackPerFrame = callBackPerFrame;
            return thread;
        }

        // Add monobehavior, if mono null or inactive thì dừng thread
        public static ProgressThread AddTo(this ProgressThread thread, MonoBehaviour mono)
        {
            if (thread == null) return null;
            thread.CallBackForMono = () =>
            {
                if (mono == null || !mono.isActiveAndEnabled)
                {
                    thread._ThreadDisposeForService();
                }
            };
            return thread;
        }

        // Start thread
        public static ProgressThread Start(this ProgressThread thread)
        {
            thread?._ThreadStartForService();
            return thread;
        }

        // Stop thread
        public static ProgressThread Stop(this ProgressThread thread)
        {
            thread?._ThreadStopForService();
            return thread;
        }
        // Restart thread
        public static ProgressThread Restart(this ProgressThread thread)
        {
            thread?._ThreadRestartForService();
            return thread;
        }

        // Dispose thread
        public static ProgressThread Dispose(this ProgressThread thread)
        {
            thread?._ThreadDisposeForService();
            return thread;
        }

        // SetView cho thread
        public static ProgressThread SetView(this ProgressThread thread, ProgressView view)
        {
            if (view != null)
            {
                view.gameObject.SetActive(true);
                view.SetSource(thread?.Adapter);
            }
            return thread;
        }

        // SetSource for thread
        public static ProgressThread SetSource(this ProgressThread thread, object source)
        {
            if (thread == null) return null;
            thread.source = source;
            return thread;
        }
    }
}