using Assets.Scripts._4.CORE.GameSystems;
using System;

[Serializable]
public class SkillResource : Resource
{
    public EnumBase.SkillTypes SkillType;
    public override Resource Clone()
    {
        return (SkillResource)this.MemberwiseClone();
    }
}