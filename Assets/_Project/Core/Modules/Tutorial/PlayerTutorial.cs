using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.Extensions;
using MergeTwo;
using TigerForge;
using UnityEngine;

public class PlayerTutorial : DataPlayerBaseGeneric<PlayerTutorialData>
{
    public void SetCompleteAllTut()
    {
        if (dataBase == null) return;

        dataBase.SetCompleteAllTut();
        Save();
    }

    public void UpdateTutorial()
    {
        dataBase?.UpdateTutorial();
    }

    public void

SynchroTutorial()
    {
        if (dataBase == null) return;

        dataBase.SynchroTutorial();

        Save();
    }

    public bool CheckTutorial(bool isShow = true)
    {
        return dataBase.CheckTutorial(isShow);
    }

    public override void Load()
    {
        try
        {
            dataBase = JsonConvert.DeserializeObject<PlayerTutorialData>(PlayerPrefs.GetString(type.ToString())) ??
                       new PlayerTutorialData();
            DebugTus();
        }
        catch
        {
            dataBase = new PlayerTutorialData();
            dataBase.stepDict.Clear();
            var tutorialType = TutorialService.TutorialStepList;

            if (tutorialType == null) return;

            foreach (var step in tutorialType)
            {
                var _tutorialData = TutorialFactory.Get(step);

                if (_tutorialData == null) break;
                Debug.LogError($"{_tutorialData.type} : {_tutorialData.status}");

                _tutorialData.status = TutorialStatus.Passed;
                _tutorialData.UpdateStatus();
                dataBase.stepDict.Add(step, _tutorialData);
            }

            TutorialContainer.isCompletedTut = true;
        }
    }

    private void DebugTus()
    {
        var tutorialType = TutorialService.TutorialStepList;
        foreach (var step in tutorialType)
        {
            var _tutorialData = TutorialFactory.Get(step);

            if (_tutorialData == null) break;
            Debug.LogError($"{_tutorialData.type} : {_tutorialData.status}");
        }
    }

    public override void Save()
    {
        base.Save();
        DebugTus();
    }

    public TutorialData GetTutorialData(TutorialStep step)
    {
        var data = dataBase.GetTutorialData(step);
        return data;
    }

    public void SetTutorialData(TutorialStep step, TutorialStatus status)
    {
        var data = dataBase.GetTutorialData(step);
        if (data != null)
        {
            data.status = status;
            if (status == TutorialStatus.Passed)
            {
                FirebaseEvent.tutorial_end.Send(new FirebaseEventConfig()
                {
                    tut_id = data.tutId,
                    step_id = data.stepId,
                    step_name = data.tutorialName
                }).Forget();
            }
        }



        dataBase.UpdateTutorial();

        Save();
    }

}

[System.Serializable]
public class PlayerTutorialData : DataBase
{
    [JsonProperty("1")] public Dictionary<TutorialStep, TutorialData> stepDict = new();
    [JsonProperty("2")] public bool isCompletedTut;

    public void SynchroTutorial()
    {
        var tutorialType = TutorialService.TutorialStepList;
        var locationDict = TutorialContainer.locationDict;

        var _isCompletedTut = true;
        foreach (var step in tutorialType)
        {
            if (!stepDict.TryGetValue(step, out var existingData))
            {
                var newData = TutorialFactory.Get(step);
                if (newData == null) continue;

                newData.status = TutorialStatus.Lock;
                newData.type = step;
                newData.UpdateStatus();
                stepDict.TryAdd(step, newData);
                
                if (newData.status != TutorialStatus.Passed)
                {
                    _isCompletedTut = false;
                    AddToLocationDictIfNotDuplicate(locationDict, newData);
                }
            }
            else
            {
                var template = TutorialFactory.Get(step);
                if (template != null)
                {
                    template.status = existingData.status;
                    template.UpdateStatus();
                    stepDict[step] = template;
                    existingData = template;
                }
                else
                {
                    existingData.UpdateStatus();
                }
                
                if (existingData.status != TutorialStatus.Passed)
                {
                    _isCompletedTut = false;
                    AddToLocationDictIfNotDuplicate(locationDict, existingData);
                }
            }
        }

        if (_isCompletedTut)
        {
            if (!isCompletedTut)
            {
                isCompletedTut = true;
            }
        }

        foreach (var step in tutorialType)
        {
            if (!stepDict.TryGetValue(step, out var dataBase) || dataBase == null)
            {
                continue;
            }

            dataBase.UpdateStatus();
            dataBase.SyncData();
            if (dataBase.status != TutorialStatus.Passed)
            {
                _isCompletedTut = false;
                AddToLocationDictIfNotDuplicate(locationDict, dataBase);
            }
        }

        TutorialContainer.isCompletedTut = _isCompletedTut;
    }

    private void AddToLocationDictIfNotDuplicate(Dictionary<Location, List<TutorialData>> locationDict, TutorialData dataBase)
    {
        if (locationDict.TryGetValue(dataBase.location, out var list))
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].type == dataBase.type) return;
            }
            list.Add(dataBase);
        }
        else
        {
            locationDict[dataBase.location] = new List<TutorialData>(4) { dataBase };
        }
    }

    public void UpdateTutorial()
    {
        if (TutorialContainer.isCompletedTut) return;

        var isCompletedTutorial = true;
        foreach (var step in stepDict)
        {
            step.Value.UpdateStatus();
            if (step.Value.status != TutorialStatus.Passed)
            {
                isCompletedTutorial = false;
            }
        }

        if (isCompletedTutorial)
        {
            TutorialContainer.isCompletedTut = true;
            TutorialContainer.HideAll();
        }
    }

    public void SetCompleteAllTut()
    {
        foreach (var step in stepDict)
        {
            var data = step.Value;
            data.status = TutorialStatus.Passed;
        }

        TutorialContainer.isCompletedTut = true;
        TutorialContainer.isRunning = false;
    }

    public TutorialData GetTutorialData(TutorialStep step)
    {
        if (stepDict.TryGetValue(step, out var data))
        {
            return data;
        }

        var newData = TutorialFactory.Get(step);
        if (newData == null) return null;

        newData.status = TutorialStatus.Lock;
        stepDict.Add(step, newData);
        return newData;
    }

    public bool CheckTutorial(bool isShow = true)
    {
        if (TutorialContainer.isCompletedTut) return false;

        var location = TutorialContainer.location;
        if (!TutorialContainer.locationDict.TryGetValue(location, out var list)) return false;

        for (int i = 0; i < list.Count; i++)
        {
            var value = list[i];
            value.UpdateStatus();
            if (value.status == TutorialStatus.Open && value.location == location)
            {
                if (isShow)
                    EventManager.EmitEventData(nameof(EventName.ShowTutorial), value.type);
                return true;
            }
        }

        return false;
    }
}

public enum Location
{
    Custom,
    Battle,
    BattleCoinRush,
    BattleLevelUp,
    BattleResult,
    Home,
    GamePlay,
    BuyCurrency,
    Expand,
    Tool,
    UnlockFeature,
    Talent,
    Heroes,
    HeroesDetail,
    Shop,
    Equipment,
    EquipmentDetail,
    ClickInfoNewEquipment,
    BoosterPlus,
    Bubble,
    ChefsBook,
    Charging,
    BuildUpGoal,
    
    UpgradeBuild
}

[System.Serializable]
public class TutorialData : DataWithOption<TutorialStep>
{
    [JsonProperty("1")] public TutorialStatus status;

    [JsonIgnore] public Location location;
    [JsonIgnore] protected TutorialStep conditionToDoThisStep;
    [JsonIgnore] protected TutorialStep breakPoint;
    [JsonIgnore] public bool isNotSwapItem;
    [JsonIgnore] public bool isNotMoveItemToCell;
    [JsonIgnore] public int tutId;
    [JsonIgnore] public int stepId;
    [JsonIgnore] public string tutorialName;
    

    public virtual void UpdateStatus()
    {
        if (status == TutorialStatus.Passed) return;
        if (type == TutorialStep.Tut1_1)
        {
            status = TutorialStatus.Open;
            return;
        }

        var dataBase = DataPlayer.GetModule<PlayerTutorial>().GetTutorialData(conditionToDoThisStep);

        if (dataBase == null)
        {
            return;
        }

        status = dataBase.status == TutorialStatus.Passed && CustomStatus() ? TutorialStatus.Open : TutorialStatus.Lock;
        if (status == TutorialStatus.Open && ShouldAutoPassWhenOpen())
        {
            MarkPassedOnStatusUpdate();
        }
    }

    protected virtual bool CustomStatus() => true;

    protected virtual bool ShouldAutoPassWhenOpen() => false;

    protected void MarkPassedOnStatusUpdate()
    {
        if (status == TutorialStatus.Passed) return;

        status = TutorialStatus.Passed;
        DataPlayer.GetModule<PlayerTutorial>()?.Save();
    }

    public void SyncFromTemplate(TutorialData template)
    {
        location = template.location;
        conditionToDoThisStep = template.conditionToDoThisStep;
        breakPoint = template.breakPoint;
    }

    public virtual void SyncData()
    {
        if (breakPoint == TutorialStep.None) return;

        if (status == TutorialStatus.Passed) return;

        {
            var breakpoint = DataPlayer.GetModule<PlayerTutorial>().GetTutorialData(breakPoint);

            if (breakpoint == null)
            {
                return;
            }

            if (breakpoint.status != TutorialStatus.Passed)
            {
                status = TutorialStatus.Open;
                breakpoint.UpdateStatus();
                return;
            }
        }
    }

    public virtual async UniTask<bool> OnExecute()
    {
        await UniTask.Yield();
        TutorialService.TurnOffEventSystem();
        var isExecute = false;
        try
        {
            isExecute = await Execute();
        }
        catch (System.Exception ex)
        {
            Debug.LogException(ex);
        }

        if (!isExecute)
        {
            var exceptionLog = "########## Error tutorial: " + type;
            Debug.LogError(exceptionLog);
            TutorialContainer.SeekExceptionAndHideTutorial();
            TutorialService.TurnOnEventSystem();
        }
        else
        {
            SendFirebaseTutorialStart();
        }

        return isExecute;
    }

    public virtual async UniTask<bool> Execute()
    {
        await UniTask.Yield();
        return false;
    }

    protected virtual void SendFirebaseTutorialStart()
    {
        FirebaseEvent.tutorial_start.Send(new FirebaseEventConfig()
        {
            tut_id = tutId,
            step_id = stepId,
            step_name = tutorialName
        }).Forget();
    }
}
