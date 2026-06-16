using System;
using System.Collections;
using System.Collections.Generic;
using _2.BUS.Models.Sound;
using Assets.Scripts._2.BUS.Models.Interfaces;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.Modules.UpdateManager;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Assets.Scripts._2.BUS.Features.Sound
{
    public class SoundPlayController : MonoBehaviour, ISoundPlay
    {
        [SerializeField] [TabGroup("Cấu hình")] [Title("Loại sound muốn play")]
        private SoundTypes _soundTypes = SoundTypes.Available;

        [ShowIf("_soundTypes", SoundTypes.Available)] [SerializeField] [TabGroup("Cấu hình")] [Title("Danh sách sound")]
        private List<SoundPlayModel> _soundList;

        [ShowIf("_soundTypes", SoundTypes.Customs)]
        [SerializeField]
        [TabGroup("Cấu hình")]
        [Title("Danh sách âm thanh tuỳ chỉnh")]
        private List<SoundPlayCustomModel> _soundCustomList;

        [SerializeField] [TabGroup("Cấu hình")] [Title("Play on enable")]
        private bool _playOnEnable;

        public List<SoundPlayCustomModel> SoundCustomList
        {
            get => _soundCustomList;
            set => _soundCustomList = value;
        }

        private void OnEnable()
        {
            if (_playOnEnable)
            {
                PlaySoundAvailable();
                PlaySoundCustom();
            }
        }

        private void OnDisable()
        {
            if (_soundList == null)
                return;

            _soundList.ForEach(x => x.IsCooldown = false);
        }

        public void PlaySoundAvailable()
        {
            if (_soundTypes == SoundTypes.Available)
            {
                if (_soundList == null)
                    return;

                foreach (var sound in _soundList)
                {
                    var playModel = sound;
                    if (!playModel.IsCooldown)
                    {
                        if (playModel.DelayStart > 0)
                        {
                            UpdateManager.Instance.DelayMethod(playModel.DelayStart, () => SoundManager.PlaySound(playModel.Sound));
                        }
                        else
                        {
                            SoundManager.PlaySound(playModel.Sound);
                        }

                        if (playModel.Cooldown > 0)
                        {
                            playModel.IsCooldown = true;
                            UpdateManager.Instance.DelayMethod(playModel.Cooldown, () => { playModel.IsCooldown = false; });
                        }
                    }
                }
            }
        }

        public void PlaySoundCustom(bool isPlay)
        {
            if (!isPlay)
            {
                return;
            }

            PlaySoundCustom();
        }

        public void PlaySoundCustom()
        {
            if (_soundCustomList == null || _soundCustomList.Count == 0)
            {
                return;
            }

            foreach (var sound in _soundCustomList)
            {
                if (!sound.IsCooldown)
                {
                    if (sound.DelayStart > 0)
                    {
                        UpdateManager.Instance.DelayMethod(sound.DelayStart,
                            () => SoundManager.PlaySound(sound.Clip[Random.Range(0, sound.Clip.Length)]));
                    }
                    else
                    {
                        SoundManager.PlaySound(sound.Clip[Random.Range(0, sound.Clip.Length)]);
                    }

                    if (sound.Cooldown > 0)
                    {
                        sound.IsCooldown = true;
                        UpdateManager.Instance.DelayMethod(sound.Cooldown, () => { sound.IsCooldown = false; });
                    }
                }
            }
        }

        public void PlaySound(List<SoundPlayCustomModel> sounds, MonoBehaviour controller)
        {
            if (sounds == null || sounds.Count == 0)
            {
                return;
            }

            foreach (var sound in sounds)
            {
                if (!sound.IsCooldown)
                {
                    if (sound.DelayStart > 0)
                    {
                        UpdateManager.Instance.DelayMethod(sound.DelayStart,
                            () => SoundManager.PlaySound(sound.Clip[Random.Range(0, sound.Clip.Length)]));
                    }
                    else
                    {
                        SoundManager.PlaySound(sound.Clip[Random.Range(0, sound.Clip.Length)]);
                    }

                    if (sound.Cooldown > 0)
                    {
                        sound.IsCooldown = true;
                        UpdateManager.Instance.DelayMethod(sound.Cooldown, () => { sound.IsCooldown = false; });
                    }

                    if (sound.IsLoop)
                    {
                        controller.StartCoroutine(LoopAudio(sound.Clip[Random.Range(0, sound.Clip.Length)]));
                    }
                }
            }
        }

        private IEnumerator LoopAudio(AudioClip audio)
        {
            float length = audio.length;

            while (true)
            {
                SoundManager.PlaySound(audio);
                yield return new WaitForSeconds(length);
            }
        }

        public enum SoundTypes
        {
            Available,
            Customs
        }
    }
}