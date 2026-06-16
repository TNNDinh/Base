using Sirenix.OdinInspector;
using TigerForge;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Modules.BaseNotification
{
    public class BaseNotification : MonoBehaviour
    {
        #region Fields

        #region Interface fields

        [SerializeField] [TabGroup("Cấu hình chung")] [Title("Event type")]
        private NotifId _notifId;

        [SerializeField] [TabGroup("Cấu hình chung")] [Title("Event type")]
        private GameObject _notifObject;

        #endregion

        #region Class fields

        private bool _isActive;

        /// <summary>
        /// Trạng thái active của Notif Object
        /// </summary>
        public bool IsActive
        {
            get => _isActive;
            set
            {
                _isActive = value;
                UpdateNotifState();
            }
        }

        #endregion

        #endregion

        #region Initialize

        protected virtual void Awake()
        {
            EventManager.StartListening(_notifId.ToString(), Execute);
        }

        private void OnDestroy()
        {
            EventManager.StopListening(_notifId.ToString(), Execute);
        }

        protected virtual void OnEnable()
        {
            Execute();
        }

        public virtual void Start()
        {
            UpdateNotifState();
        }

        #endregion

        #region Functions

        /// <summary>
        /// Update lại trạng thái của notif
        /// </summary>
        private void UpdateNotifState()
        {
            if (_notifObject != null)
                _notifObject.SetActive(IsActive);
        }

        /// <summary>
        /// Thực thi hoặc tính toán lại
        /// </summary>
        public virtual void Execute()
        {
        }

        #endregion
    }
}