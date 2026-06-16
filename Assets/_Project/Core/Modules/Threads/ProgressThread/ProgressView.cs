using System;
using Game.Runtime;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

public class ProgressView : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private Text timeCountDown;
    [SerializeField] private bool isReverse;


    public Action callback;

    public float FillAmount
    {
        get => GetReversibleFill(image.fillAmount);
        set => image.fillAmount = GetReversibleFill(value);
    }

    private const int FullFill = 1;
    private float GetReversibleFill(float fill) => isReverse ? FullFill - fill : fill;


    private IProgress _progress;

    public void SetSource(IProgress progress)
    {
        if (progress != null)
        {
            progress.Current.RemoveListener(_ => UpdateView());
            progress.Max.RemoveListener(_ => UpdateView());
        }

        _progress = progress;

        if (progress != null)
        {
            progress.Current.AddListener(_ => UpdateView());
            progress.Max.AddListener(_ => UpdateView());
        }

        UpdateView();
    }

    private void OnDisable()
    {
        SetSource(null);
        callback = null;
    }

    private void OnDestroy()
    {
        SetSource(null);
        callback = null;
    }

    private void UpdateView()
    {
        if (_progress is null)
        {
            UpdateViewDefault();
            return;
        }

        var current = _progress.Current.Value;
        var max = _progress.Max.Value;

        if (max == default)
        {
            UpdateViewDefault();
            return;
        }

        if (timeCountDown != null)
        { 
            //timeCountDown.text = ((long)(max - current)).ToTimeSpanString2();
        }

        if (_progress.StartTime == -1)
        {
            FillAmount = current / max;
        }
        else
        {
            var mileStone = _progress.EndTime - _progress.StartTime;
            FillAmount = (mileStone - max + current) / mileStone;
        }

        if (FillAmount >= 1)
        {
            callback?.Invoke();
            callback = null;
        }
    }

    private void UpdateViewDefault()
    {
        FillAmount = GetReversibleFill(default);
    }

    public void SetRangeTimeTxt(float startTime, float maxTime)
    {
        if (timeCountDown != null)
        {
            //timeCountDown.text = ((long)(maxTime - startTime)).ToTimeSpanString2();
        }
    }

    public void SetTimeError()
    {
        if (timeCountDown != null)
            timeCountDown.text = "##########";
    }
}

public interface IProgress
{
    ObservableFloat Current { get; }
    ObservableFloat Max { get; }

    long StartTime { set; get; }
    long EndTime { set; get; }
}

public class AdaptedProgress : IProgress
{
    public ObservableFloat Current { get; set; }
    public ObservableFloat Max { get; set; }
    public long StartTime { set; get; }
    public long EndTime { set; get; }
}

public static class IProgressAdapterExtension
{
    public static IProgress ToIProgress(this ICooldownObservable observable)
    {
        return new AdaptedProgress
        {
            Current = observable.CooldownCurrent,
            Max = observable.CooldownMax,
        };
    }

    public static IProgress ToIProgress(this IDurationObservable observable)
    {
        return new AdaptedProgress
        {
            Current = observable.DurationCurrent,
            Max = observable.DurationMax,
        };
    }
}


public interface ICooldownObservable
{
    ObservableFloat CooldownCurrent { get; }
    ObservableFloat CooldownMax { get; }
}

public interface IDurationObservable
{
    ObservableFloat DurationCurrent { get; }
    ObservableFloat DurationMax { get; }
}