using Assets.Scripts._2.BUS.Features.Sound;
using Assets.Scripts._4.CORE.GameSystems;
using Sirenix.OdinInspector;
using UnityEngine;

namespace _Project.Features._Systems.Sound
{
    public class PlaySound : MonoBehaviour
    {
        [SerializeField]
        private EnumBase.Sounds sound;

        private bool isPlayed;
        private string soundType;
        public AudioClip audio;
        public bool playOnEnable;
        public bool stopOnDisable;

        private void OnEnable()
        {
            if (playOnEnable)
            {
                if (isPlayed)
                {
                    return;
                }
                isPlayed = true;
                Play();
            }
        }

        public void Play()
        {
            if (sound == EnumBase.Sounds.none)
            {
                return;
            }
            if (audio == null)
            {
                SoundManager.PlaySound(sound);
            }
            else
            {
                SoundManager.PlaySound(audio);
            }
        }

        private void OnDisable()
        {
            isPlayed = false;
            if (stopOnDisable)
            {
                SoundManager.StopSound();
            }
        }
    }
}