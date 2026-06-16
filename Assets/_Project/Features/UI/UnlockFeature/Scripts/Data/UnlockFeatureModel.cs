using System;
using Assets.Scripts._4.CORE.GameSystems;

[Serializable]
public class UnlockFeatureModel
{
    public EnumBase.Features feature;
    public FeatureTypes type;
    public UnlockFeatureType unlockType;
    public int unlockValue;
    public string tag;
    public bool showWhenOpen;
}