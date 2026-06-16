using Assets.Scripts._4.CORE.GameSystems;
using Sirenix.OdinInspector;
using System.Collections;
using Assets.Scripts._2.BUS.Systems;
using BlackFace.Libraries.Modules.UIModule;
using MergeTwo;
using Cysharp.Threading.Tasks;
using TigerForge;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace _Project.Visual.ArtAsset.UI.Prefab.Money_Bar_Template
{
    public class RestoreCurrencyController : MoneyBarSlider
    {
        [SerializeField] [TabGroup("Cấu hình")]
        private GameObject _popup;

        [SerializeField] [TabGroup("Cấu hình")]
        private Text _energyCooldown;

        [SerializeField] [TabGroup("Cấu hình")]
        private GameObject _unLimitObjects;

        private IEnumerator _coroutine;        

        private void Start()
        {
            GetComponent<Button>()?.onClick.AddListener(() =>
            {
                // if (PlayerResource.IsMaxEnergy())
                // {
                //     GameSystems.ShowSimpleMessage("energy_is_max");
                //     return;
                // }
                //
                // UIManager.Instance.Show(EnumBase.Features.HeartRefill).Forget();

                UIManager.Instance.Show(EnumBase.Features.BuyCurrency,
                    data: new BuyCurrencyProperty(null, EnumBase.MoneyTypes.Energy)).Forget();
            });
            EventManager.StartListening(nameof(EventName.ResourceUiChanged), CheckShowPopupOnResourceChange);
            SetMaxValue(PlayerResource.GetLimitEnergy());
        }

        protected override void OnEnable()
        {
            base.OnEnable();
            ShowPopup();
        }
        private void CheckShowPopupOnResourceChange()
        {
            if (!gameObject.activeInHierarchy)
                return;

            var data = EventManager.GetData<OnCurrencyChangeEventData>(nameof(EventName.ResourceUiChanged));
            if (data.MoneyType != moneyType)
            {
                return;
            }

            if (_coroutine != null)
                StopCoroutine(_coroutine);

            var shouldShowPopup = !PlayerResource.IsMaxEnergy() || PlayerResource.IsInfinityEnergy();
            _popup?.gameObject.SetActive(shouldShowPopup);
            if (shouldShowPopup)
            {
                _coroutine = ShowEnergyText();
                StartCoroutine(_coroutine);
            }

            _unLimitObjects.SetActive(PlayerResource.IsInfinityEnergy());
        }

        private void ShowPopup()
        {
            if (!gameObject.activeInHierarchy)
                return;

            if (_coroutine != null)
                StopCoroutine(_coroutine);

            var shouldShowPopup = !PlayerResource.IsMaxEnergy() || PlayerResource.IsInfinityEnergy();
            _popup?.gameObject.SetActive(shouldShowPopup);
            if (shouldShowPopup)
            {
                _coroutine = ShowEnergyText(); // Tạo mới mỗi lần, không dùng lại instance cũ
                StartCoroutine(_coroutine);
            }

            _unLimitObjects.SetActive(PlayerResource.IsInfinityEnergy());
        }

        private IEnumerator ShowEnergyText()
        {
            var delayTime = new WaitForSecondsRealtime(1f);

            while (true)
            {
                _unLimitObjects.SetActive(PlayerResource.IsInfinityEnergy());
                // var secondTime = PlayerResource.IsInfinityEnergy() ? (PlayerResource.PlayerData.EndTimeInfinityEnergy - TimeManager.GetNow()) : (PlayerDataManager.PlayerResource.dataBase.LastTimeRestoreEnergy +
                //              PlayerResource.DelaySecondToRestoreEnergy) -
                //              TimeManager.GetNow();
                var secondTime = PlayerResource.IsInfinityEnergy()
                    ? (PlayerResource.PlayerData.EndTimeInfinityEnergy - TimeManager.GetNow())
                    : PlayerDataManager.PlayerResource.dataBase.LastTimeRestoreEnergy +
                      /*(long)DataManager.GeneralConfig.GetData().restoreEnergyTime*/
                      (long)PlayerResource.GetTimeRestoreEnergy() -
                      TimeManager.GetNow();
                if (secondTime >= 0)
                {
                    _energyCooldown.text = TimeManager.GetRemainingTimeToString(secondTime);
                }

                yield return delayTime;
            }
        }
    }
}