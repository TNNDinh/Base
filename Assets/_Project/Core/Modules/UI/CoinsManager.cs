using System;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class CoinsManager : MonoBehaviour
{
    public static readonly string CoinEventName = "coin_flyer";

    [SerializeField] private Image animatedCoinPrefab;
    [SerializeField] private RectTransform target;
    [SerializeField] private RectTransform inventory;
    [SerializeField] private MoneyTargetDict moneyTypeTarget = new();
    [SerializeField] private int maxIcon;

    [Space]
    [Header("Animation settings")]
    [SerializeField]
    [Range(0.5f, 0.9f)]
    public float minAnimDuration;

    [SerializeField][Range(0.9f, 2f)] public float maxAnimDuration;

    [SerializeField] private Ease easeCoinScale;
    [SerializeField] private float scaleCoiDuration = 0.5f;
    [SerializeField] private float startScaleCoin = 1.5f;
    [SerializeField] private float endScaleCoin = 0.5f;
    [SerializeField] private Ease easeScale;
    [SerializeField] private float scaleDuration = 0.5f;
    [SerializeField] private float scale = 2f;
    [SerializeField] private Ease easeMove;
    [SerializeField] private float spread;

    private void Awake()
    {
        EventManager.StartListening(CoinEventName, AddCoins);
    }

    // private async void Animate(FlyCoinData flyCoinData)
    // {
    //     target = inventory;
    //
    //     if (moneyTypeTarget.ContainsKey(flyCoinData.moneyType))
    //     {
    //         target = moneyTypeTarget[flyCoinData.moneyType];
    //     }
    //
    //     if (flyCoinData.resourceType != EnumBase.ResourceTypes.Money)
    //     {
    //         target = null;
    //     }
    //
    //     var resource = new Resource(flyCoinData.resourceType, (int)flyCoinData.moneyType, 0);
    //     var sprite = PlayerResource.GetResImage(flyCoinData.resourceType, (int)flyCoinData.moneyType);
    //     var count = flyCoinData.amount < maxIcon ? flyCoinData.amount : maxIcon;
    //     var coins = new List<Image>();
    //     var soundCount = 0;
    //     for (int i = 0; i < count; i++)
    //     {
    //         //extract a coin from the pool
    //         Image coin = BlackFacePoolingManager.Instance.Show<Image>(animatedCoinPrefab.gameObject, transform);
    //         coins.Add(coin);
    //         coin.transform.SetAsLastSibling();
    //         coin.gameObject.SetActive(true);
    //         coin.sprite = sprite;
    //         var fromPos = flyCoinData.collectedCoinPosition;
    //         var targetPos = inventory.transform.position;
    //         if (target != null)
    //         {
    //             targetPos = target.transform.position;
    //         }
    //
    //         if (flyCoinData.targetPos != new Vector3())
    //         {
    //             targetPos = flyCoinData.targetPos;
    //         }
    //
    //         //move coin to the collected coin pos
    //         coin.transform.position = flyCoinData.posType == PosType.World
    //             ? Camera.main.WorldToScreenPoint(fromPos)
    //             : fromPos;
    //         coin.transform.position +=
    //             new Vector3(Random.Range(-spread, spread), Random.Range(-spread, spread), 0f);
    //         //animate coin to target position
    //         float duration = Random.Range(minAnimDuration, maxAnimDuration);
    //         coin.transform.localScale = Vector3.one * startScaleCoin;
    //         coin.transform.DOScale(endScaleCoin, scaleCoiDuration).SetUpdate(true);
    //         coin.transform.DOMove(targetPos, duration)
    //             .SetEase(easeMove)
    //             .OnComplete(() =>
    //             {
    //                 soundCount++;
    //                 if (soundCount % 2 == 0)
    //                 {
    //                     // SoundManager.PlaySound(EnumBase.Sounds.sfx_collect_gold);
    //                     soundCount = 0;
    //                 }
    //
    //                 //executes whenever coin reach target position
    //                 coin.gameObject.SetActive(false);
    //                 if (target != null)
    //                 {
    //                     target.DOScale(scale, scaleDuration).SetEase(easeScale).SetUpdate(true).onComplete += () =>
    //                     {
    //                         target.DOScale(Vector3.one, scaleDuration).SetEase(easeScale).SetUpdate(true);
    //                     };
    //                 }
    //                 VibrateManager.Vibrate(3);
    //
    //                 coin.DOKill();
    //                 coins.Remove(coin);
    //                 coin.gameObject.SetActive(false);
    //             }).SetUpdate(true);
    //     }
    //
    //     await UniTask.Delay((int)maxAnimDuration * 1000);
    //     foreach (var item in coins)
    //     {
    //         if (item.gameObject.activeSelf)
    //         {
    //             item.gameObject.SetActive(false);
    //         }
    //     }
    //
    //     target.DOScale(Vector3.one, scaleDuration).SetEase(easeScale).SetUpdate(true);
    // }

    public void AddCoins()
    {
        var data = EventManager.GetData(CoinEventName);
        if (data is FlyCoinData flyData)
        {
            //Animate(flyData);
        }
    }

    public static void Active(Vector3 pos, long value, EnumBase.MoneyTypes mType)
    {
        var coinFlyData = new FlyCoinData();
        coinFlyData.collectedCoinPosition = pos;
        coinFlyData.amount = (int)value;
        coinFlyData.moneyType = mType;
        coinFlyData.resourceType = EnumBase.ResourceTypes.Money;
        coinFlyData.posType = PosType.UI;
        EventManager.EmitEventData(CoinEventName, coinFlyData);
    }
}

public class FlyCoinData
{
    public EnumBase.MoneyTypes moneyType;
    public Vector3 collectedCoinPosition;
    public Vector3 targetPos;
    public int amount;
    public PosType posType;
    public EnumBase.ResourceTypes resourceType;
}

[Serializable]
public class MoneyTargetDict : SerializableDictionary<EnumBase.MoneyTypes, RectTransform>
{
}

public enum PosType
{
    World,
    UI,
}