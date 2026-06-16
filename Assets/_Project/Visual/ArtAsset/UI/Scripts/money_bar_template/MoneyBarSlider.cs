using System;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using DG.Tweening;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;

public class MoneyBarSlider : MonoBehaviour
{
    public Slider slider;
    public Image icon;
    public Text value;
    public EnumBase.MoneyTypes moneyType;
    public float maxValue;

    [SerializeField] private bool isShowMaxValue = true;
    [SerializeField] private float countUpDuration = 0.5f;

    private readonly Queue<long> _pendingDeltas = new();

    private long _displayValue;
    private long _targetAnimValue;
    protected Tween _countTween;
    protected bool _isInitialized;

    public long DisplayValue => _displayValue;

    public bool HasPendingPresentation => _pendingDeltas.Count > 0 || IsTweenActive();

    protected virtual void OnEnable()
    {
        EventManager.StartListening(nameof(EventName.ResourceUiChanged), OnResourceUiChanged);

        if (!_isInitialized)
        {
            SyncFromWalletImmediate();
            return;
        }

        long wallet = PlayerResource.GetCurrencyValue(moneyType);
        if (wallet < _displayValue)
            SyncFromWalletImmediate();
    }

    protected virtual void OnDisable()
    {
        EventManager.StopListening(nameof(EventName.ResourceUiChanged), OnResourceUiChanged);
        _pendingDeltas.Clear();
        KillActiveTween();
    }

    public void SetMaxValue(float max)
    {
        maxValue = max;
        SetData(_displayValue);
    }

    public void EnqueueCatchUpToWallet()
    {
        if (moneyType == EnumBase.MoneyTypes.None)
            return;

        long delta = PlayerResource.GetCurrencyValue(moneyType) - _displayValue;
        if (delta != 0)
            EnqueueDelta(delta);
        else
            TryDrainDeltaQueue();
    }

    protected void SyncFromWalletImmediate()
    {
        _pendingDeltas.Clear();
        KillActiveTween();

        if (moneyType == EnumBase.MoneyTypes.None)
            return;

        _displayValue = PlayerResource.GetCurrencyValue(moneyType);
        _targetAnimValue = _displayValue;
        _isInitialized = true;
        SetData(_displayValue);
    }

    private void OnResourceUiChanged()
    {
        if (moneyType == EnumBase.MoneyTypes.None)
            return;

        var data = EventManager.GetData<OnCurrencyChangeEventData>(nameof(EventName.ResourceUiChanged));
        if (data.MoneyType != moneyType)
            return;

        if (data.Delta == 0)
            return;

        if (data.ApplyImmediate)
            ApplyDeltaImmediate(data.Delta);
        else
            EnqueueDelta(data.Delta);
    }

    private void EnqueueDelta(long delta)
    {
        if (delta == 0)
            return;

        if (!_isInitialized)
        {
            SyncFromWalletImmediate();
            return;
        }

        delta = ClampDeltaToWallet(delta);
        if (delta == 0)
        {
            TryDrainDeltaQueue();
            return;
        }

        long target = _displayValue + delta;
        if (target == _displayValue)
        {
            TryDrainDeltaQueue();
            return;
        }

        _pendingDeltas.Enqueue(target);
        TryDrainDeltaQueue();
    }

    private long ClampDeltaToWallet(long delta)
    {
        if (moneyType == EnumBase.MoneyTypes.None || !_isInitialized)
            return delta;

        long wallet = PlayerResource.GetCurrencyValue(moneyType);
        long maxDelta = wallet - _displayValue;
        if (delta > 0)
            return Math.Min(delta, maxDelta);
        if (delta < 0)
            return Math.Max(delta, maxDelta);
        return 0;
    }

    private void ApplyDeltaImmediate(long delta)
    {
        if (!_isInitialized)
        {
            SyncFromWalletImmediate();
            return;
        }

        delta = ClampDeltaToWallet(delta);
        if (delta == 0)
            return;

        _displayValue += delta;
        SetData(_displayValue);

        if (IsTweenActive())
        {
            KillActiveTween();
            if (_displayValue < _targetAnimValue)
                AnimateToValue(_targetAnimValue, TryDrainDeltaQueue);
            else
                TryDrainDeltaQueue();
        }
    }

    private void TryDrainDeltaQueue()
    {
        if (!isActiveAndEnabled || moneyType == EnumBase.MoneyTypes.None)
            return;

        if (IsTweenActive())
            return;

        if (_pendingDeltas.Count == 0)
        {
            ReconcileWithWalletIfNeeded();
            return;
        }

        if (!_isInitialized)
        {
            SyncFromWalletImmediate();
            return;
        }

        long target = _pendingDeltas.Dequeue();
        long delta = ClampDeltaToWallet(target - _displayValue);
        if (delta == 0)
        {
            TryDrainDeltaQueue();
            return;
        }

        target = _displayValue + delta;
        if (target == _displayValue)
        {
            TryDrainDeltaQueue();
            return;
        }

        AnimateToValue(target, TryDrainDeltaQueue);
    }

    private void ReconcileWithWalletIfNeeded()
    {
        if (moneyType == EnumBase.MoneyTypes.None || !_isInitialized)
            return;

        long actual = PlayerResource.GetCurrencyValue(moneyType);
        if (_displayValue == actual)
            return;

        AnimateToValue(actual, TryDrainDeltaQueue);
    }

    protected void KillActiveTween()
    {
        if (_countTween == null)
            return;

        var tween = _countTween;
        _countTween = null;

        if (tween.IsActive())
            tween.Kill(false);
    }

    private bool IsTweenActive()
    {
        return _countTween != null && _countTween.IsActive();
    }

    protected void AnimateToValue(long targetValue, Action onComplete = null)
    {
        if (!_isInitialized)
        {
            _displayValue = targetValue;
            _targetAnimValue = targetValue;
            _isInitialized = true;
            SetData(_displayValue);
            onComplete?.Invoke();
            return;
        }

        if (_displayValue == targetValue)
        {
            SetData(_displayValue);
            onComplete?.Invoke();
            return;
        }

        if (IsTweenActive() && _targetAnimValue == targetValue)
            return;

        KillActiveTween();
        _targetAnimValue = targetValue;

        _countTween = DOTween.To(
                () => _displayValue,
                x =>
                {
                    _displayValue = x;
                    SetData(_displayValue);
                },
                targetValue,
                countUpDuration)
            .SetEase(Ease.OutQuad)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable)
            .OnComplete(() =>
            {
                _displayValue = targetValue;
                _countTween = null;
                onComplete?.Invoke();
            })
            .OnKill(() => { _countTween = null; });
    }

    private void SetData(long number)
    {
        slider.maxValue = maxValue;

        if (isShowMaxValue)
            value.text = $"{number.MoneyConvert()}/{maxValue}";
        else
            value.text = $"{number.MoneyConvert()}";

        if (icon != null)
            icon.sprite = PlayerResource.GetCurrencyImage(moneyType);

        slider.value = Mathf.Clamp(number, slider.minValue, slider.maxValue);
    }
}
