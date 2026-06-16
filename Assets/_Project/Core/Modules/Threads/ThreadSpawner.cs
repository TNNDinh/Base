using System;
using System.Collections.Generic;
using DG.Tweening;

namespace Game.Runtime
{
    public class ThreadSpawner : SingletonTemporary<ThreadSpawner>
    {
        public Dictionary<int, IThread> threadsRelease = new();
        public Dictionary<int, Stopwatch> stopwatchsRelease = new();


        private int threadCounter;
        private int stopwatchConter;




        public Stopwatch GetAStopwatch()
        {
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.OnKill += RemoveRelease;
            stopwatchConter++;
            stopwatch.ID = stopwatchConter;
            stopwatchsRelease.Add(stopwatch.ID, stopwatch);
            return stopwatchsRelease[stopwatch.ID];
        }

        public IThread GetAThread()
        {
            IThread thread = new ThreadBase();
            threadCounter++;
            thread.SetId(threadCounter);
            threadsRelease.Add(thread.ID, thread);
            thread.OnKill += RemoveRelease;
            return threadsRelease[threadCounter];
        }

        private void RemoveRelease(Stopwatch stopwatch)
        {
            if (m_ShuttingDown) return;
            stopwatchsRelease.Remove(stopwatch.ID);
        }

        private void RemoveRelease(IThread thread)
        {
            if (m_ShuttingDown) return;
            threadsRelease.Remove(thread.ID);
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            KillAllReleased();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus)
            {
                PauseAllReleased();
                m_ShuttingDown = true;
                return;
            }

            m_ShuttingDown = false;
            ContinueAllReleased();
        }

        private void KillAllReleased()
        {
            foreach (var thread in threadsRelease)
            {
                DOTween.Kill(thread.Value.ID);
            }

            foreach (var stopwatch in stopwatchsRelease)
            {
                DOTween.Kill(stopwatch.Value.ID);
            }
        }

        private void PauseAllReleased()
        {
            foreach (var thread in threadsRelease)
            {
                thread.Value.Pause();
            }

            foreach (var stopwatch in stopwatchsRelease)
            {
                stopwatch.Value.Stop();
            }
        }

        private void ContinueAllReleased()
        {
            foreach (var thread in threadsRelease)
            {
                thread.Value.Play();
            }
            foreach (var stopwatch in stopwatchsRelease)
            {
                stopwatch.Value.Start();
            }
        }


        protected override void OnApplicationQuit()
        {
            base.OnApplicationQuit();
            //   KillAll() or PauseAll() ... let check it and thay thế
            KillAllReleased();
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus)
            {
                ContinueAllReleased();
                return;
            }

            PauseAllReleased();
        }
    }
}