using System;
using UnityEngine;

namespace _2.BUS.Models.Sound
{
    [Serializable]
    public class SoundPlayCustomModel
    {
        public AudioClip[] Clip;
        [Min(0)] public float DelayStart;
        public float Cooldown;
        public bool IsLoop;
        [NonSerialized] public bool IsCooldown;
    }
}