using UnityEngine;

namespace BlackFace.Libraries.Modules.UIModule
{
    public sealed class FeatureClickBlock
    {
        private int _consumedFrame = -1;
        private bool _isLocked;

        public bool IsLocked => _isLocked;

        public bool TryConsume()
        {
            if (_isLocked || (_consumedFrame != -1 && _consumedFrame <= Time.frameCount + 5))
                return false;

            _consumedFrame = Time.frameCount;
            return true;
        }

        public void Lock() => _isLocked = true;

        public void Reset()
        {
            _isLocked = false;
            _consumedFrame = -1;
        }
    }
}
