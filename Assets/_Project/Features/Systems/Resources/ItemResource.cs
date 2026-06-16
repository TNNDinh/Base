
using System;
using Assets.Scripts._4.CORE.GameSystems;

public class ItemResource : Resource
{
    //public EnumBase.ItemTypes ItemType => DataManager.Items.GetTypeById(resId);
    public virtual EnumBase.ItemRarities Rarity { get; set; }
    public virtual Guid InventoryId { get; set; } = Guid.NewGuid();

    public override Resource Clone()
    {
        return (ItemResource)this.MemberwiseClone();
    }
}