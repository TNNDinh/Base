using System;

namespace Game.Runtime
{
    public interface IEventStopwatch<T>
    {
        event Action<T> OnStart;
        event Action<T> OnComplete;
        event Action<T> OnInterval;
        event Action<T> OnStop;
        event Action<T> OnKill;

    }
}