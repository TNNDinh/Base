using System;
using Assets.Scripts._4.CORE.GameSystems;

namespace _2.BUS.Models.Sound
{
    [Serializable]
    public struct SoundPlayModel
    {
        public EnumBase.Sounds Sound;
        public float DelayStart;
        public float Cooldown;
        [NonSerialized] public bool IsCooldown;
    }
}