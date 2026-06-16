using System.Collections;
using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TigerForge;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using Vector3 = UnityEngine.Vector3;

public class MoneyBarView : MonoBehaviour
{
    public Image icon;
    public Text value;
    public EnumBase.MoneyTypes moneyType;
    private UnityAction _clickActionCustom;
    [SerializeField] private bool haveActionOnClick = true;
    [SerializeField] private float countUpDuration = 0.5f;
    [SerializeField] private Transform iconPlus;

    private long _displayValue;
    private long _targetValue;
    private Tween _countTween;
    private bool _isInitialized;

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(OnClick);
    }

    public virtual void OnEnable()
    {
        EventManager.StartListening(EventName.RunIncreaseCurrency, UpdateView);
        EventManager.StartListening(EventName.RemoveResource, UpdateView);
        InitializeDisplayValue();
        SetData(_displayValue);
        UpdateView();
    }

    public virtual void OnDisable()
    {
        icon.transform.localScale = Vector3.one;
        EventManager.StopListening(EventName.RunIncreaseCurrency, UpdateView);
        EventManager.StopListening(EventName.RemoveResource, UpdateView);
        _countTween?.Kill();
    }

    private void InitializeDisplayValue()
    {
        if (!_isInitialized && moneyType != EnumBase.MoneyTypes.None)
        {
            _displayValue = PlayerResource.GetCurrencyValue(moneyType);
            _isInitialized = true;
        }
    }

    private bool _pendingUpdate;

    private void UpdateView()
    {
        if (moneyType == EnumBase.MoneyTypes.None || _pendingUpdate) return;
        _pendingUpdate = true;
        UniTask.Void(async () =>
        {
            await UniTask.NextFrame();
            _pendingUpdate = false;
            if (this == null || !gameObject.activeInHierarchy) return;
            AnimateToValue(PlayerResource.GetCurrencyValue(moneyType));
        });
    }

    private void AnimateToValue(long targetValue)
    {
        bool tweenActive = _countTween != null && _countTween.IsActive();
        bool tweenPlaying = tweenActive && _countTween.IsPlaying();
        //Debug.Log($"[MoneyBar:{moneyType}] AnimateToValue | display={_displayValue} _target={_targetValue} newTarget={targetValue} | tweenActive={tweenActive} tweenPlaying={tweenPlaying}");

        if (!_isInitialized)
        {
            //Debug.Log($"[MoneyBar:{moneyType}] -> NOT INITIALIZED, set direct");
            _displayValue = targetValue;
            _targetValue = targetValue;
            _isInitialized = true;
            SetData(_displayValue);
            return;
        }

        if (_displayValue == targetValue)
        {
           // Debug.Log($"[MoneyBar:{moneyType}] -> SAME as display, SetData only");
            SetData(_displayValue);
            return;
        }

        if (targetValue < _displayValue)
        {
            //Debug.Log($"[MoneyBar:{moneyType}] -> SUBTRACT, set direct {_displayValue}->{targetValue}");
            _targetValue = targetValue;
            _countTween?.Kill();
            _displayValue = targetValue;
            SetData(_displayValue);
            return;
        }

        if (_targetValue == targetValue && tweenPlaying)
        {
            //Debug.Log($"[MoneyBar:{moneyType}] -> SAME target tween playing, SKIP");
            return;
        }

        //Debug.Log($"[MoneyBar:{moneyType}] -> START TWEEN {_displayValue}->{targetValue}");
        _targetValue = targetValue;
        _countTween?.Kill();

        _countTween = DOTween.To(
            () => _displayValue,
            x =>
            {
                _displayValue = x;
                SetData(_displayValue);
            },
            targetValue,
            countUpDuration
        ).SetEase(Ease.OutQuad)
        .OnComplete(() =>
        {
            _displayValue = targetValue;
            SetData(_displayValue);
            _countTween = null; // clear trước khi DOTween recycle object
        })
        .OnKill(() => _countTween = null);
    }

    public void ChangeMoneyType(EnumBase.MoneyTypes type)
    {
        moneyType = type;
        _isInitialized = false;
        InitializeDisplayValue();
        UpdateView();
    }

    public void ScaleIcon()
    {
        icon.transform.DOScale(Vector3.one * 1.4f, 0.1f)
            .OnComplete(() => { icon.transform.DOScale(Vector3.one, 0.1f); });
    }

    private void SetData(long number)
    {
        icon.gameObject.SetActive(false);
        StartCoroutine(RefreshTextSize(value, number.MoneyConvert()));
        icon.sprite = PlayerResource.GetCurrencyImage(moneyType);
        icon.gameObject.SetActive(true);

    }
    
    IEnumerator RefreshTextSize(Text value, string text)
    {
        value.resizeTextForBestFit = true;
        value.text = text;
        yield return null; // chờ 1 frame để layout update
        // int fittedSize = value.cachedTextGenerator.fontSizeUsedForBestFit;
        // value.resizeTextForBestFit = false;
        // value.fontSize = fittedSize;
    }

    public void SetOnClick(UnityAction action)
    {
        _clickActionCustom = action;
    }

    private void OnClick()
    {
        if (!haveActionOnClick) return;
        if (_clickActionCustom != null)
        {
            _clickActionCustom.Invoke();
            return;
        }

        switch (moneyType)
        {
            case EnumBase.MoneyTypes.Diamonds:
                if (!UIManager.Instance.IsFeatureActiving(EnumBase.Features.Shop))
                {
                    HomeSceneManager.OpenShopAndSnapTo(6);
                }
                break;
            case EnumBase.MoneyTypes.Gold:
            // case EnumBase.MoneyTypes.HeroOrb:
            //     HomeSceneManager.OpenShopAndSnapTo(7);
            //     break;
            case EnumBase.MoneyTypes.Energy:
                if (PlayerResource.IsMaxEnergy())
                {
                    GameSystems.ShowSimpleMessage("energy_is_max");
                    return;
                }

                UIManager.Instance.Show(EnumBase.Features.HeartRefill).Forget();

                break;
        }
    }
}