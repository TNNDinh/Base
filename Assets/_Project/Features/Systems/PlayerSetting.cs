using System;
using Assets.Scripts._4.CORE.GameSystems;
using UnityEngine;

[Serializable]
public class PlayerSettingData
{
    public long CreatedTime;
    public long OnlineTime;
    public bool Vibrate = true;
    public float MusicVolume = 1f;
    public float SoundVolume = 1f;
    public bool MusicOn = true;
    public bool SoundOn = true;
    public SystemLanguage Language = SystemLanguage.Unknown;
}

public class PlayerSetting : DataPlayerBaseGeneric<PlayerSettingData>
{
    public bool GetVibrate() => dataBase?.Vibrate ?? true;
    public float GetMusic() => (dataBase?.MusicOn ?? true) ? (dataBase?.MusicVolume ?? 1f) : 0f;
    public float GetSound() => (dataBase?.SoundOn ?? true) ? (dataBase?.SoundVolume ?? 1f) : 0f;

    public void SetMusicVolumne(float value)
    {
        if (dataBase != null) dataBase.MusicVolume = value;
    }

    public void SetSoundVolume(float value)
    {
        if (dataBase != null) dataBase.SoundVolume = value;
    }

    public void SetOnOffMusic(bool isOn)
    {
        if (dataBase != null) dataBase.MusicOn = isOn;
    }

    public void SetOnOffSound(bool isOn)
    {
        if (dataBase != null) dataBase.SoundOn = isOn;
    }

    public void SetLanguage(SystemLanguage language)
    {
        if (dataBase != null) dataBase.Language = language;
    }
}
