using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Inventory : MonoBehaviour
{
    [SerializeField] int maxSlot = 20;
    public int MaxSlot => maxSlot;

    [SerializeField] private List<ItemInstance> itemList = new List<ItemInstance>();
    public List<ItemInstance> ItemList => itemList;
    //public List<ItemInstance> ItemList => itemList
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void AddItem(ItemInstance newItem)
    {
        itemList.Add(newItem);
    }
}
