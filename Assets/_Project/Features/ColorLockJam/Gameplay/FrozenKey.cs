using TigerForge;
using UnityEngine;

namespace ColorLockJam
{
    /// <summary>
    /// A key encased in ice with an unlock counter. It cannot be dragged while frozen; each time ANY lock
    /// is opened the counter drops by one, and at zero the ice breaks and the key behaves normally.
    /// Unlocks at level 26.
    /// </summary>
    public class FrozenKey : Key
    {
        [SerializeField] private int _freezeCount = 1;

        public bool IsFrozen => _freezeCount > 0;
        public int FreezeCount => _freezeCount;

        public void Init(int colorId, int freezeCount)
        {
            base.Init(colorId);
            _freezeCount = Mathf.Max(0, freezeCount);
        }

        public override bool CanDrag => !IsFrozen;

        private void OnEnable()
        {
            EventManager.StartListening(EventName.CljLockOpened, OnLockOpened);
        }

        private void OnDisable()
        {
            EventManager.StopListening(EventName.CljLockOpened, OnLockOpened);
        }

        private void OnLockOpened()
        {
            if (_freezeCount <= 0) return;
            _freezeCount--;
            if (_freezeCount <= 0)
            {
                OnIceBroken();
            }
        }

        /// <summary>Hook for VFX/SFX when the ice shatters (wired in the prefab/juice pass).</summary>
        protected virtual void OnIceBroken()
        {
        }
    }
}
