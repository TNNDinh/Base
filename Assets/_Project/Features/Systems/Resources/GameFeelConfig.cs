using System;
using DG.Tweening;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "GameFeelConfig", menuName = "Game custom/Game Feel Config")]
public class GameFeelConfig : ScriptableObject
{
    [Header("Scale")]
    public float _scaleStart = 0.8f;
    public float _scaleEnd = 1f;
    public float _scaleOpenTime = 0.25f;
    public float _scaleCloseTime = 0.2f;
    public Ease _openTween = Ease.OutBack;
    public Ease _closeTween = Ease.InBack;

    [Header("Fade")]
    public float _fadeStart = 0f;
    public float _fadeEnd = 1f;
    public float _fadeOpenDuration = 0.25f;
    public float _fadeCloseDuration = 0.2f;
}
