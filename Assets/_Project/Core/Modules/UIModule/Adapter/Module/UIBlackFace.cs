using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class UIBlackFace : IUIFramework
{
    public void Show(string key, params object[] custom)
    {
        var data = custom.Length > 0 ? custom[0] : null;
        var grp = custom.Length > 1 ? (UIManager.UIGroupName) custom[1] : UIManager.UIGroupName.Modal_Container;
        UIManager.Instance.Show(Utils.ParseEnum<EnumBase.Features>(key), grp, data: data).Forget();
    }

    public void Close(string key)
    {
        UIManager.Instance.CloseFeature(Utils.ParseEnum<EnumBase.Features>(key));
    }

    public void Close(string key, Action onComplete)
    {
        UIManager.Instance.CloseFeature(Utils.ParseEnum<EnumBase.Features>(key));
    }

    public void CloseLastUI()
    {
        UIManager.Instance.CloseLastestUI();
    }
}
