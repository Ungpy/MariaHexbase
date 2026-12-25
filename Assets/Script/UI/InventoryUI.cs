using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : BaseUI
{
    [SerializeField] Inventory currentInv;
    [SerializeField] GridLayoutGroup SlotContainerGrid;
    [SerializeField] ItemSlot ItemSlot_PREFAB;
    [SerializeField] ItemInvComp ItemInvComp_PREFAB;

    private Dictionary<int, ItemSlot> slotDict = new Dictionary<int, ItemSlot>();
    Canvas rootCanvas;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rootCanvas = UIManager.Instance.RootCanvas;

        BindInventory(currentInv);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void BindInventory(Inventory targetInv)
    {
        currentInv = targetInv;
        currentInv.OnAddedItem += (_) => RefreshUI();
        RefreshUI();
    }

    void RefreshUI()
    {
        //delete all slot
        int childnum = SlotContainerGrid.transform.childCount;
        for (int i = 0; i < childnum; i++)
        {
            //Debug.Log("Destroy Child " + i);
            Destroy(SlotContainerGrid.transform.GetChild(i).gameObject);
        }
        slotDict.Clear();

        //create new whole slot with item
        if (currentInv == null) return;

        for (int i = 0; i < currentInv.CurrentItemCount; i++)
        {
            ItemSlot newSlot = Instantiate(ItemSlot_PREFAB, SlotContainerGrid.gameObject.transform);
            //newSlot.name = "slot" + i;
            BindItemSlot(newSlot);
            slotDict[i] = newSlot;
        }

        //add item to slot

        int counter = 0;
        foreach (var item in currentInv.ItemList)
        {
            ItemInvComp invComp = Instantiate(ItemInvComp_PREFAB, slotDict[counter].Slot.transform);
            //Debug.Log(invComp.name);
            //invComp.name = "GG";
            //Debug.Log(slotDict[counter].name);
            BindItemInvComp(invComp);

            invComp.Item = item;
            invComp.name = item.itemSO.ItemName;

            counter++;
        }
    }

    private void ReactToDragedOBJ(ItemInvComp invcomp)
    {
        invcomp.transform.SetParent(rootCanvas.gameObject.transform);
        invcomp.transform.SetAsLastSibling();
    }
    private void BindItemInvComp(ItemInvComp invcomp)
    {
        invcomp.OnBeginDragEV += ReactToDragedOBJ;
        invcomp.OnBeingDestroy += UnbindItemInvComp;
    }
    private void UnbindItemInvComp(UIComponent Ininvcomp)
    {
        if (Ininvcomp is not ItemInvComp invcomp) return;

        invcomp.OnBeginDragEV -= ReactToDragedOBJ;
        invcomp.OnBeingDestroy -= UnbindItemInvComp;
    }


    private void BindItemSlot(ItemSlot Inslot)
    {
        Inslot.OnRecieveDropItem += ValidateDropedItem;
        Inslot.OnBeingDestroy += UnbindItemSlot;
    }
    private void UnbindItemSlot(UIComponent Inslot)
    {
        if (Inslot is not ItemSlot slot) return;

        slot.OnBeingDestroy -= UnbindItemSlot;
    }
    private void ValidateDropedItem(ItemSlot slot, ItemInvComp inItem)
    {
        bool isSuccess = currentInv.AddItem(inItem.Item);
        slot.ApplyDropResult(isSuccess, inItem);

    }
}
