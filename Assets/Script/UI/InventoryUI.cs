using System.Collections.Generic;
using System.ComponentModel;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class InventoryUI : BaseUI, IInventoryBaseUI
{
    //[SerializeField] Inventory currentInv;
    [SerializeField] GridLayoutGroup SlotContainerGrid;
    [SerializeField] ItemSlot ItemSlot_PREFAB;
    [SerializeField] ItemInvComp ItemInvComp_PREFAB;

    [SerializeField] protected MonoBehaviour inventoryOJB_Inspector;
    protected IInventoryBase inventory { get => inventoryOJB_Inspector as IInventoryBase; set { inventoryOJB_Inspector = value as MonoBehaviour; } }
    public virtual IInventoryBase Inventory => inventory;
    [SerializeField] protected BaseCharacter character;
    public BaseCharacter Character => character;

    private Dictionary<int, ItemSlot> slotDict = new Dictionary<int, ItemSlot>();
    Canvas rootCanvas;
    [SerializeField] private InvDropArea dropArea1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rootCanvas = UIManager.Instance.RootCanvas;
        BindInventory(inventory);

        dropArea1.OnDropedItemComp += HandleItemOnDropArea;
    }

    protected void CreateInvItemComp(ItemSlot slot, ItemInstance item)
    {
        ItemInvComp invComp = Instantiate(ItemInvComp_PREFAB, slot.gameObject.transform);
        BindItemInvComp(invComp);

        invComp.Item = item;
        invComp.name = item.itemSO.ItemName;
        invComp.CurrentInv = Inventory;

        slot.ItemOBJ = invComp;
    }

    void BindInventory(IInventoryBase targetInv)
    {
        inventory = targetInv;
        inventory.OnAddedItem += (_) => RefreshUI();
        inventory.OnRemoveItem += (_) => RefreshUI();
        RefreshUI();
    }

    void UnbindInventory(Inventory targetInv)
    {
        targetInv.OnAddedItem -= (_) => RefreshUI();
        targetInv.OnRemoveItem -= (_) => RefreshUI();
        RefreshUI();
    }

    public virtual void RefreshUI()
    {
        if(!(inventory is Inventory inv))
        {
            return;
        }

        //delete all slot
        int childnum = SlotContainerGrid.transform.childCount;
        for (int i = 0; i < childnum; i++)
        {
            //Debug.Log("Destroy Child " + i);
            Destroy(SlotContainerGrid.transform.GetChild(i).gameObject);
        }
        slotDict.Clear();

        //create new whole slot with item
        if (inventory == null) return;

        for (int i = 0; i < inv.CurrentItemCount; i++)
        {
            ItemSlot newSlot = Instantiate(ItemSlot_PREFAB, SlotContainerGrid.gameObject.transform);
            //newSlot.name = "slot" + i;
            BindItemSlot(newSlot);
            slotDict[i] = newSlot;
        }

        //add item to slot

        int counter = 0;
        foreach (var item in inv.ItemList)
        {
            CreateInvItemComp(slotDict[counter], item);
            counter++;
        }
    }

    private void ReactToDragedOBJ(ItemInvComp invcomp)
    {
        //Debug.Log(rootCanvas.name);
        invcomp.transform.SetParent(UIManager.Instance.RootCanvas.gameObject.transform);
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
        Inslot.OnRecieveDropItem += TransferItem;
        Inslot.OnBeingDestroy += UnbindItemSlot;
    }
    private void UnbindItemSlot(UIComponent Inslot)
    {
        if (Inslot is not ItemSlot slot) return;

        slot.OnBeingDestroy -= UnbindItemSlot;
    }

    protected void HandleItemOnDropArea(ItemInvComp itemComp , InvDropArea dropArea)
    {
        bool isSuccess = CallCharacterTransferItem(itemComp , dropArea);

        if (isSuccess)
        {
            itemComp.AcceptDrop();
        }
        else
        {
            itemComp.DenialDrop();
        }
    }

    protected virtual bool CallCharacterTransferItem(ItemInvComp itemComp, InvDropArea dropArea)
    {
        return character.TransferItem(itemComp.CurrentInv, inventory, itemComp.Item);
    }

    private void TransferItem(ItemInstance inItem, IInventoryBase sourceInv, ItemSlot slot = null)
    {
        character.TransferItem(sourceInv, inventory, inItem);
        //ไม่ต้องทำอะไรต่อ เพราะถ้า inv เปลี่ยน เราก็ฟังแล้วก็ refresh อยุ่แล้ว
    }

    //private void EVHTransferItem(bool isSuccess) //EVH = event handle
    //{

    //}
}
