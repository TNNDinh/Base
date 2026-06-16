// using Cysharp.Threading.Tasks;
// using Ezg.Localization;
// using Game.Runtime;
// using Sirenix.OdinInspector;
// using UnityEngine;
// using UnityEngine.UI;
//
// public class GiftCodeWindow : ModalCommon
// {
//     [TabGroup("GiftCode")]
//     [SerializeField] private InputField inputField;
//
//     [TabGroup("GiftCode")]
//     [SerializeField] private Button buttonClaim;
//
//     protected override async void Awake()
//     {
//         UILoader.ShowWaitingScreenLogin();
//         await GiftCodeService.GetGiftCode();
//         UILoader.CloseWaitingScreenLogin();
//     }
//
//     private void Start()
//     {
//         buttonClaim.onClick.AddListener(() =>
//         {
//             ClaimCode().Forget();
//         });
//     }
//
//     private async UniTask ClaimCode()
//     {
//         var code = inputField.text;
//         if (GiftCodeService.CheckGiftCodeAvailable(code))
//         {
//             await GiftCodeService.ClaimCode(code);
//             //UILoader.PopModal().Forget();
//         }
//         else
//         {
//             var content = Localization.Current.Get("setting", "gift_code_wrong");
//             UILoader.ShowNotification(content);
//         }
//     }
// }