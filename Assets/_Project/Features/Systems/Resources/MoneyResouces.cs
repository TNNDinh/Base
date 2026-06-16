using Assets.Scripts._4.CORE.GameSystems;
using System;

[Serializable]
public class MoneyResouces : Resource
{
    public EnumBase.MoneyTypes MoneyType => (EnumBase.MoneyTypes)resId;
    public override Resource Clone()
    {
        return (MoneyResouces)this.MemberwiseClone();
    }
}