using UnityEngine;
using System.Collections;

public class RPGDefaultStats : RPGStatCollection {
    protected override void ConfigureStats() {
        //var stamina = CreateOrGetStat<RPGAttribute>(RPGStatType.Stamina);
        //stamina.StatType = "Stamina";
        //stamina.StatBaseValue = 10;

        //var wisdom = CreateOrGetStat<RPGAttribute>(RPGStatType.Wisdom);
        //wisdom.StatType = "Wisdom";
        //wisdom.StatBaseValue = 5;

        //var health = CreateOrGetStat<RPGVital>(RPGStatType.Health);
        //health.StatType = "Health";
        //health.StatBaseValue = 100;
        //health.AddModifier(new RPGStatModBasePercent());
        //health.AddLinker(new RPGStatLinkerBasic(CreateOrGetStat<RPGAttribute>(RPGStatType.Stamina), 10f));
        //health.UpdateLinkers();
        //health.SetCurrentValueToMax();

        //var mana = CreateOrGetStat<RPGVital>(RPGStatType.Mana);
        //mana.StatType = "Mana";
        //mana.StatBaseValue = 2000;
        //mana.AddLinker(new RPGStatLinkerBasic(CreateOrGetStat<RPGAttribute>(RPGStatType.Wisdom), 50f));
        //mana.UpdateLinkers();
        //mana.SetCurrentValueToMax();
    }
}
