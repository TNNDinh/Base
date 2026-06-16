using System;
using System.Collections.Generic;
using Assets.Scripts._2.BUS.Features.Sound;
using BlackFace.Libraries.Modules.UIModule;
using BrunoMikoski.AnimationSequencer;
using DG.Tweening;
using Sirenix.OdinInspector;
using TigerForge;
using UnityEngine;


public class ScreenDontDestroyController : FeatureBaseController
{
    private bool isInit = false;

    // public virtual void Open()
    // {
    //     if (!isClose) return;
    //     Hide(false);
    // }

    [SerializeField] [TabGroup("Cấu hình riêng")]
    private List<DOTweenAnimation> _tweensOpen = new List<DOTweenAnimation>();

    [SerializeField] [TabGroup("Cấu hình riêng")]
    private AnimationSequencerController _sequencerController;

    // protected override void AnimUI()
    // {
    //
    // }

    public void Hide(bool isHide)
    {
        if (!isInit && !isHide)
        {
            isInit = true;
            return;
        }

        isClose = isHide;
        //this.ThisCanvasGroup.DOKill();
        //MainUI.DOKill();
        //MainBackground?.DOKill();
        int alpha = isHide ? 0 : 1;
        if (isHide)
        {
            this.ThisCanvasGroup.blocksRaycasts = false;
            AnimCloseUI(() => { this.ThisCanvasGroup.alpha = alpha; WhenHide();});
        }
        else
        {
            this.ThisCanvasGroup.alpha = alpha;
            this.ThisCanvasGroup.blocksRaycasts = true;
            WhenShow();
            foreach (var tween in _tweensOpen)
            {
                tween.DORestart();
            }

            if (_sequencerController)
                _sequencerController.Play();
        }
    }

    protected virtual void WhenHide()
    {
        EventManager.EmitEvent(nameof(EventName.OnCloseFeature));
    }

    protected virtual void WhenShow()
    {
        AnimOpenUI();
        TutorialContainer.HideFinger();
        EventManager.EmitEvent(nameof(EventName.OnShowFeature));
    }

    public override void CloseMe(Action completeAction = null)
    {
        Hide(true);
    }
}