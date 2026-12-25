using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    //[SerializeField] int maxSlot = 20;
    //public int MaxSlot => maxSlot;

    public int CurrentItemCount => itemList.Count;
    [SerializeField] private List<ItemInstance> itemList = new List<ItemInstance>();
    public List<ItemInstance> ItemList => itemList;


    public event Action<ItemInstance> OnAddedItem;
    public bool AddItem(ItemInstance newItem)
    {
        itemList.Add(newItem);
        OnAddedItem?.Invoke(newItem);
        return true;
    }
}
