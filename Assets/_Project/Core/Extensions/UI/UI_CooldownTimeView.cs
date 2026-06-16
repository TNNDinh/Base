using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.GameSystems;
using Sirenix.OdinInspector;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Assets._Project.Core.Extensions.UI
{
    public class UI_CooldownTimeView : MonoBehaviour
    {
        [SerializeField] [TabGroup("Cấu hình")]
        private CooldownTypes _cooldownType;

        private Text _cooldownText;

        /// <summary>
        /// Sự kiện khi kết thúc cooldown
        /// </summary>
        private UnityAction _customActionEndCooldown;

        private IEnumerator _customAction;

        private enum CooldownTypes
        {
            NextDay,
            NextWeek,
            NextMonth,
            Custom,
        }

        private void Awake()
        {
            _cooldownText = GetComponentInChildren<Text>(true);
        }

        private void OnEnable()
        {
            if (_cooldownText != null && _cooldownType != CooldownTypes.Custom)
            {
                StartCoroutine(ShowCooldownTime());
            }
        }

        private IEnumerator ShowCooldownTime()
        {
            var delayTime = new WaitForSeconds(1);
            while (true)
            {
                _cooldownText.text = TimeManager.GetRemainingTimeToString(_cooldownType switch
                {
                    CooldownTypes.NextDay => TimeManager.GetRemainingTimeToNextDay(),
                    CooldownTypes.NextWeek => TimeManager.GetRemainingTimeToNextWeek(),
                    CooldownTypes.NextMonth => TimeManager.GetRemainingTimeToNextMonth(),
                    _ => 0,
                });

                yield return delayTime;
            }
        }

        public void InitCustomCooldown(long endTime, UnityAction callbackEndAction = null)
        {
            _cooldownText = GetComponentInChildren<Text>(true);

            _customActionEndCooldown = callbackEndAction;
            if (_customAction != null)
            {
                StopCoroutine(_customAction);
            }

            _customAction = ShowCooldownTimeCustom(endTime);
            StartCoroutine(_customAction);
        }

        private IEnumerator ShowCooldownTimeCustom(long endTime)
        {
            var delayTime = new WaitForSeconds(1);
            //var localize = GameSystems.Localize("end_in");
            var cooldown = endTime - TimeManager.GetOnlineNow();
            while (cooldown > 0)
            {
                if (_cooldownText == null)
                {
                    Debug.Log("aaaaaaaaaaaaaaaaaa");
                    yield break;
                }

                _cooldownText.text =
                    TimeManager.GetRemainingTimeToString(
                        cooldown); //string.Format(localize, TimeManager.GetRemainingTimeToString(cooldown));
                yield return delayTime;
                cooldown = endTime - TimeManager.GetOnlineNow();
            }

            _customActionEndCooldown?.Invoke();
        }
    }
}