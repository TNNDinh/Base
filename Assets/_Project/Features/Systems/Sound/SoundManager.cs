using Assets.Scripts._4.CORE.GameSystems;
using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using _2.BUS.Models.Sound;
using MergeTwo;
using UnityEngine;

namespace Assets.Scripts._2.BUS.Features.Sound
{
    public static class SoundManager
    {
        private static Dictionary<EnumBase.Sounds, AudioClip> _soundStorage;

        private static readonly HashSet<AudioClip> _currentlyPlayingOneShots = new HashSet<AudioClip>();

        private static readonly Dictionary<AudioClip, Coroutine> _oneShotCleanupCoroutines =
            new Dictionary<AudioClip, Coroutine>();

        public static AudioSource MusicSource;
        public static AudioSource SoundSource;

        private static float defaultVolumeMusic = 1f;
        private static float defaultVolumeSfx = 0.5f;

        private static MonoBehaviour _coroutineRunner;

        private static MonoBehaviour CoroutineRunner
        {
            get
            {
                if (_coroutineRunner == null)
                {
                    GameObject go = new GameObject("SoundManager_CoroutineRunner");
                    _coroutineRunner = go.AddComponent<MonoBehaviourHelper>();
                    UnityEngine.Object.DontDestroyOnLoad(go);
                    go.hideFlags = HideFlags.HideInHierarchy;
                }

                return _coroutineRunner;
            }
        }

        public static void Initialize()
        {
            MusicSource = new GameObject("MusicSource").AddComponent<AudioSource>();
            SoundSource = new GameObject("SoundSource").AddComponent<AudioSource>();
            UnityEngine.Object.DontDestroyOnLoad(MusicSource.gameObject);
            UnityEngine.Object.DontDestroyOnLoad(SoundSource.gameObject);
            LoadSound();
        }

        /// <summary>
        /// Load toàn bộ âm thanh trong game
        /// </summary>
        private static void LoadSound()
        {
            if (_soundStorage != null)
                return;

            _soundStorage = new Dictionary<EnumBase.Sounds, AudioClip>();

            foreach (EnumBase.Sounds sound in (EnumBase.Sounds[])Enum.GetValues(typeof(EnumBase.Sounds)))
            {
                _soundStorage.Add(sound, ResLoader.Load<AudioClip>("Sounds/" + sound));
            }
        }

        public static void Initialize(AudioSource music, AudioSource se)
        {
            MusicSource = music;
            SoundSource = se;
        }

        public static void SetOnOffMusic(bool isOn)
        {
            MusicSource.volume = isOn ? defaultVolumeMusic : 0;
            PlayerDataManager.Settings.SetOnOffMusic(isOn);
            PlayerDataManager.Settings.Save();
        }
        
        public static void SetOnOffMusicNotSave(bool isOn)
        {
            MusicSource.volume = isOn ? defaultVolumeMusic : 0;
        }

        public static void SetOnOffSound(bool isOn)
        {
            SoundSource.volume = isOn ? defaultVolumeSfx : 0;
            PlayerDataManager.Settings.SetOnOffSound(isOn);
            PlayerDataManager.Settings.Save();
        }
        
        public static void SetOnOffSoundNotSave(bool isOn)
        {
            SoundSource.volume = isOn ? defaultVolumeSfx : 0;
        }

        public static void SetVolumeMusicSource(float value)
        {
            MusicSource.volume = value;
            PlayerDataManager.Settings.SetMusicVolumne(value);
            PlayerDataManager.Settings.Save();
        }

        public static void SetVolumeSoundSource(float value)
        {
            SoundSource.volume = value;
            PlayerDataManager.Settings.SetSoundVolume(value);
            PlayerDataManager.Settings.Save();
        }

        public static void UpdateVolumes()
        {
            SetVolumeMusicSource(PlayerDataManager.Settings.GetMusic());
            SetVolumeSoundSource(PlayerDataManager.Settings.GetSound());
            PlayerDataManager.Settings.Save();
        }

        public static void PlayMusic(AudioClip clip, bool isLoop = false)
        {
            if (PlayerDataManager.Settings.GetMusic() == 0)
                return;
            // if (MusicSource != null && MusicSource.clip != null && clip != null)
            // {
            //     Debug.Log("aaaaaaaaaaaaaa" + MusicSource.clip.name + " " + clip.name);
            // }
            
            if (MusicSource.clip == clip && MusicSource.isPlaying)
                return;

            MusicSource.loop = isLoop;
            MusicSource.DOFade(0, .0f).SetUpdate(true).OnComplete(() =>
            {
                MusicSource.clip = clip;
                MusicSource.Play();
                MusicSource.DOFade(PlayerDataManager.Settings.GetMusic(), .5f).SetUpdate(true);
            });
        }

        public static void StopMusic()
        {
            MusicSource.DOFade(0f, .5f).SetUpdate(true).OnComplete(() => { MusicSource.Stop(); });
        }

        public static void StopSound()
        {
            SoundSource.Stop();
        }

        public static void PlaySound(EnumBase.Sounds soundEnum)
        {
            if (_soundStorage == null || !_soundStorage.TryGetValue(soundEnum, out AudioClip clip) || clip == null)
                return;

            PlaySound(clip);
        }

        public static void PlaySound(AudioClip clip, bool isLockOneShot = false)
        {
            if (SoundSource == null)
                Initialize();

            if (SoundSource == null || clip == null)
                return;

            if (PlayerDataManager.Settings.GetSound() == 0 || SoundSource.volume == 0)
                return;

            if (isLockOneShot)
            {
                if (_currentlyPlayingOneShots.Contains(clip))
                    return;
            }

            SoundSource.PlayOneShot(clip);

            if (isLockOneShot)
            {
                _currentlyPlayingOneShots.Add(clip);

                if (_oneShotCleanupCoroutines.TryGetValue(clip, out Coroutine oldCoroutine) && oldCoroutine != null)
                {
                    CoroutineRunner.StopCoroutine(oldCoroutine);
                }

                Coroutine cleanup = CoroutineRunner.StartCoroutine(RemoveFromPlayingAfterDuration(clip));
                _oneShotCleanupCoroutines[clip] = cleanup;
            }
        }

        private static IEnumerator RemoveFromPlayingAfterDuration(AudioClip clip)
        {
            float duration = clip.length;
            yield return new WaitForSeconds(duration);

            _currentlyPlayingOneShots.Remove(clip);
            _oneShotCleanupCoroutines.Remove(clip);
        }

        public static void StopAllOneShots()
        {
            if (SoundSource != null)
                SoundSource.Stop();

            _currentlyPlayingOneShots.Clear();

            if (_coroutineRunner != null)
            {
                foreach (var coroutine in _oneShotCleanupCoroutines.Values)
                {
                    if (coroutine != null)
                        _coroutineRunner.StopCoroutine(coroutine);
                }

                _oneShotCleanupCoroutines.Clear();
            }
        }

        public static void Cleanup()
        {
            StopAllOneShots();
            if (_coroutineRunner != null)
                UnityEngine.Object.Destroy(_coroutineRunner.gameObject);
        }

        #region General functions

        public static void PlaySoundUIButtonSelect()
        {
            PlaySound(DataManager.SoundConfig.ButtonSelect);
        }

        #endregion
    }
}