using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;

public class BuyCurrencyProperty
{
    public List<Resource> Rewards;
    public EnumBase.MoneyTypes MoneyType;

    public BuyCurrencyProperty(List<Resource> rewards, EnumBase.MoneyTypes moneyType)
    {
        Rewards = rewards;
        MoneyType = moneyType;
    }
}
