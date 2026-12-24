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
        RefreshUI();
    }

    void RefreshUI()
    {
        //delete all slot
        int childnum = SlotContainerGrid.transform.childCount;
        for (int i = 0; i < childnum; i++)
        {
            Debug.Log("Destroy Child " + i);
            Destroy(SlotContainerGrid.transform.GetChild(i).gameObject);
        }
        slotDict.Clear();

        //create new whole slot with item
        if (currentInv == null) return;

        for (int i = 0; i < currentInv.MaxSlot; i++)
        {
            ItemSlot newSlot = Instantiate(ItemSlot_PREFAB, SlotContainerGrid.gameObject.transform);
            slotDict[i] = newSlot;
        }

        //add item to slot

        int counter = 0;
        foreach (var item in currentInv.ItemList)
        {
            ItemInvComp invComp = Instantiate(ItemInvComp_PREFAB, slotDict[counter].gameObject.transform);
            BindItemInvComp(invComp);

            invComp.Item = item;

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
        invcomp.OnDestroy += UnbindItemInvComp;
    }
    private void UnbindItemInvComp(ItemInvComp invcomp)
    {
        gameObject.transform.SetParent(rootCanvas.gameObject.transform);
        gameObject.transform.SetAsLastSibling();
    }
}
