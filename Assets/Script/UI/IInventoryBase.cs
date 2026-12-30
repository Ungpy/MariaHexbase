using UnityEngine;

public interface IInventoryBase
{
    bool RemoveItem(ItemInstance item);
    //bool ReceiveUIDrop(ItemSlot slot, ItemInstance item);
    
}

public interface IInventoryBaseUI
{
    IInventoryBase Inventory { get; }
    BaseCharacter Character { get; }

    void RefreshUI();
    //bool RemoveItem(ItemInstance item);
}