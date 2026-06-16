using Assets.Scripts._2.BUS.Systems;
using TigerForge;
using UnityEngine;

namespace Assets._Project.Features._Systems
{
    /// <summary>
    /// Bật tắt cheat sẽ bật tắt object này
    /// </summary>
    public class GameCheatObjectController : MonoBehaviour
    {
        //public bool IsBattleCheatUI;
        public bool IsOnlyEditor; 

        void Start()
        {
            EventManager.StartListening(nameof(EventName.CheatChanged), ShowObject);
            EventManager.StartListening(nameof(EventName.BattleCheatUpdateUI), ShowObject);
            ShowObject();
        }

        private void ShowObject()
        {
                gameObject.SetActive(GameSystems.isCheat);

            if (IsOnlyEditor)
            {
#if UNITY_EDITOR
                    gameObject.SetActive(GameSystems.isCheat);
#else
                gameObject.SetActive(false);
#endif
            }
        }
    }
}