using Assets.Scripts._4.CORE.Frameworks;
using System;

public class U : Singleton<U>
{
    public Action GameplayLifeCycleUpdate;
    public Action GameplayLifeNextSceneClear;

    public Action DontDestroyUpdate;

    public void Update()
    {
        GameplayLifeCycleUpdate?.Invoke();
        DontDestroyUpdate?.Invoke();
    }

    public void ClearGameplayLifeCycleUpdate()
    {
        GameplayLifeCycleUpdate = null;
    }

    private void OnDestroy()
    {
        DontDestroyUpdate = null;
    }

    private void OnDestroyPerframe()
    {
        DontDestroyUpdate = null;
    }
}