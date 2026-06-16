using Assets._Project.Core.Modules.FirebaseModule;
using Assets.Scripts._2.BUS.Systems;
using Assets.Scripts._4.CORE.Extensions;
using BlackFace.Libraries.Modules.UIModule;
using Sirenix.OdinInspector;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace MergeTwo.Assets._Project.Features.UI.UnlockFeature.Scripts.Controller
{
    internal class UnlockFeatureController : FeatureBaseController
    {
        [SerializeField]
        [TabGroup("Cấu hình")]
        private Text _unlockText;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private Text _featureName;

        [SerializeField]
        [TabGroup("Cấu hình")]
        private Image _featureImage;

        protected override void LoadData()
        {
            base.LoadData();

            var featureInThisLevel = DataManager.UnlockFeature.dataGroups.FirstOrDefault(x => x.unlockValue == PlayerDataManager.Campaign.Level);

            Debug.Log("Unlock " + featureInThisLevel.feature);

            if (featureInThisLevel != null)
            {
                _featureImage.sprite = ResLoader.Load<Sprite>("Images/IconFeature/icon_feature_" + (int)featureInThisLevel.feature);
                _unlockText.text = GameSystems.Localize(featureInThisLevel.type == FeatureTypes.Feature ? "unlock_feature" : "unlock_booster");
                _featureName.text = GameSystems.Localize(featureInThisLevel.feature.ToString().ToSnakeCase().ToLower());
            }
        }
    }
}