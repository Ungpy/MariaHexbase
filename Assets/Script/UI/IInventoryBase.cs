using System;
using System.Collections.Generic;
using UnityEngine;

public interface IInventoryBase
{
    public event Action<ItemInstance> OnAddedItem;
    public event Action<ItemInstance> OnRemoveItem;
    bool RemoveItem(ItemInstance item);
    //List<ItemInstance> ItemList { get; }
    //bool ReceiveUIDrop(ItemSlot slot, ItemInstance item);

}

public interface IInventoryBaseUI
{
    IInventoryBase Inventory { get; }
    BaseCharacter Character { get; }

    void RefreshUI();
    //bool RemoveItem(ItemInstance item);
}