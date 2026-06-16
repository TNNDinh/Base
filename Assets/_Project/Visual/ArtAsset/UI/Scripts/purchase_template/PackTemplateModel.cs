using System;
using System.Collections.Generic;
using Assets.Scripts._4.CORE.GameSystems;

[Serializable]
public class PackTemplateModel
{
    public string packName;
    public string ProductId;
    public RewardsService.CostRequire costRequire;
    public List<PackPurchaseInfo> purchaseList = new();

    public virtual Resource[] GetRewards() => Array.Empty<Resource>();
}

[Serializable]
public class PackPurchaseInfo
{
    public PurchaseType purchaseType;
}
