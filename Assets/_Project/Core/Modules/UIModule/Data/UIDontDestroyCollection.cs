using System;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using UnityEngine;


public class UIDontDestroyCollection : ScriptableObject
{
    public UIDontDestroyModel[] dataGroups;
}
[Serializable]
public class UIDontDestroyModel
{
    public EnumBase.Features feature;
    public UIManager.UIGroupName group = UIManager.UIGroupName.Overlay_Container;
}