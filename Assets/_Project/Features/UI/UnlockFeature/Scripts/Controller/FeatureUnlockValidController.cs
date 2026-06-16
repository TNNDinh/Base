using System;
using System.Linq;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using Cysharp.Threading.Tasks;
using Sirenix.OdinInspector;
using TigerForge;
using UnityEngine;

namespace Assets.Scripts._2.BUS.Features.UnlockFeature
{
    public class FeatureUnlockValidController : MonoBehaviour
    {
        [SerializeField] [Required] [TabGroup("Cấu hình tính năng")]
        private EnumBase.Features _feature;

        [SerializeField] [Required] [TabGroup("Cấu hình tính năng")]
        private bool _isRevese;


        private void OnEnable()
        {
            Unlock();
            //EventManager.StartListening(EventName.UpdateResource, OnEnable);
            EventManager.StartListening(EventName.UnlockFeature, OnEnable);
        }

        private void Unlock()
        {
            try
            {
                gameObject.SetActive(_isRevese
                    ? !UnlockFeatureService.IsUnlocked(_feature)
                    : UnlockFeatureService.IsUnlocked(_feature));
            }
            catch (Exception e)
            {
                gameObject.SetActive(false);
            }
        }
    }
}