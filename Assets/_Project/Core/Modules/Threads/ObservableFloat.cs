using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;


public interface IObservable<T>
{
    T Value { get; set; }
    void AddListener(Action<T> action);
    void RemoveListener(Action<T> action);
}

[Serializable]
public class ObservableFloat : IObservable<float>
{
    private float _field;

    [ShowInInspector]
    public float Value
    {
        get => _field;
        set
        {
            if (_field == value) return;

            _field = value;

            _onValueChanged.ForEach(action => action?.Invoke(_field));
        }
    }

    private readonly List<Action<float>> _onValueChanged = new ();


    public void AddListener(Action<float> action)
    {
        if (_onValueChanged.Contains(action)) return;
        _onValueChanged.Add(action);
    }

    public void RemoveListener(Action<float> action)
    {
        _onValueChanged.Remove(action);
    }
}