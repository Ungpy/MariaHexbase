using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEditorInternal.Profiling.Memory.Experimental;
using UnityEngine;

public class Inventory : MonoBehaviour, IInventoryBase
{
    //[SerializeField] int maxSlot = 20;
    //public int MaxSlot => maxSlot;

    public int CurrentItemCount => itemList.Count;
    [SerializeField] private List<ItemInstance> itemList;
    public List<ItemInstance> ItemList => itemList;

    //private BaseCharacter character = new BaseCharacter("DefaultInvChar");
    //public BaseCharacter Character => character;

    public event Action<ItemInstance> OnAddedItem;
    public event Action<ItemInstance> OnRemoveItem;
    public bool AddItem(ItemInstance newItem)
    {
        Debug.Log("ItemAdded");
        itemList.Add(newItem);
        OnAddedItem?.Invoke(newItem);
        return true;
    }

    public bool RemoveItem(ItemInstance item)
    {
        itemList.Remove(item);
        OnRemoveItem?.Invoke(item);
        return true;
    }

    public void MoveItemToEquipmentInv(InventoryEquipment invEquip, EEquipmentSlot slot,ItemInstance item)
    {
        invEquip.SetEquipment(slot, item);
        RemoveItem(item);
    }

    //public bool ReceiveUIDrop(ItemInstance item)
    //{
    //    throw new NotImplementedException();
    //}

    //public bool ReceiveUIDrop(ItemSlot slot, ItemInstance item)
    //{
    //    throw new NotImplementedException();
    //}
}
