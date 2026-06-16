using System;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.Extensions;
using Assets.Scripts._4.CORE.GameSystems;
using BlackFace.Libraries.Modules.UIModule;
using MergeTwo;
using Sirenix.OdinInspector;
using UnityEngine;

[Serializable]
[CreateAssetMenu(fileName = "ResourcesAssetLoader", menuName = "Game custom/General Assets")]
public class GeneralAssets : ScriptableObject
{
    [SerializeField]
    [TabGroup("Cấu hình")]
    public GameObject TooltipElement;

    [SerializeField]
    [TabGroup("Cấu hình")]
    public GameObject TooltipImageButtonElement;

    [SerializeField]
    [TabGroup("Cấu hình")]
    public Color32 CurrencyEnough;

    [SerializeField]
    [TabGroup("Cấu hình")]
    public Color32 CurrencyNotEnough;

    [SerializeField]
    [TabGroup("Cấu hình")]
    public GameObject[] GameObjectManualLoad;

    [SerializeField] public SerializableDictionary<EnumBase.ItemRarities, Color32> ColorRarites;
}
