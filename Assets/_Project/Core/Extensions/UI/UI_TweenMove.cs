using DG.Tweening;
using Sirenix.OdinInspector;
using UnityEngine;

namespace Assets.Scripts._4.CORE.Extensions
{
    public class UI_TweenMove
    {
        [SerializeField] [TabGroup("Cấu hình")]
        private bool _useCurve;

        [ShowIf("_useCurve", true)] [SerializeField] [TabGroup("Cấu hình")]
        private AnimationCurve _animCurve;

        [ShowIf("_useCurve", false)] [SerializeField] [TabGroup("Cấu hình")]
        private Ease _easeAnim;

        [SerializeField] [TabGroup("Cấu hình")]
        private float _speed;

        [SerializeField] [TabGroup("Cấu hình")]
        private bool _playOnAwake;

        [SerializeField] [TabGroup("Cấu hình")]
        private bool _isLoop;
    }
}