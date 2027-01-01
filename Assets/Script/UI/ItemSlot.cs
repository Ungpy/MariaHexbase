using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemSlot : InvDropArea, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField] public ItemInvComp ItemOBJ;
    //public ItemInvComp ItemOBJ => itemOBJ;
    [SerializeField] private GameObject slotRef;
    public GameObject Slot => slotRef;
    private Image slotIMG;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        //slotImg = gameObject.GetComponent<Image>();
        Setup();
    }
    void Start()
    {

    }

    private void Setup()
    {
        //slotRef = gameObject.transform.GetChild(0).gameObject;
        //Debug.Log(slotRef.name);
        slotIMG = slotRef.GetComponent<Image>();
        ItemOBJ = GetItemRef();

        if (!slotIMG) Debug.LogError("slotIMG is null");

        if (ItemOBJ != null)
        {
            if(ItemOBJ.Item == null)
            {
                Destroy(ItemOBJ.gameObject);
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        slotIMG.color = Color.yellow;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        slotIMG.color = Color.white;
    }

    /// <summary> ไอเทมที่ถูกลากมา, Invต้นทาง, ช่องปลายทางที่รับของ </summary>
    public virtual event Action<ItemInstance, IInventoryBase ,ItemSlot> OnRecieveDropItem;
    //public void OnDrop(PointerEventData eventData) //ทำงานร่วมกับ ItemInvComp น่าจะทำงานก่นอ OnEndDrag
    //{
    //    base.OnDrop(eventData);
    //}

    protected override void HandleDropedInput(PointerEventData eventData)
    {
        base.HandleDropedInput(eventData);

        ItemInvComp draggedItem = eventData.pointerDrag.GetComponent<ItemInvComp>();
        if (draggedItem == null) return;

        if (ValidateItem(draggedItem))
        {
            OnRecieveDropItem?.Invoke(draggedItem.Item, draggedItem.CurrentInv, this);
        }
    }

    protected virtual bool ValidateItem(ItemInvComp draggedItem)
    {
        return IsEmpty() && draggedItem.Item.itemSO.Tag.Contains(EItemTag.item);
    }

    public bool IsEmpty()
    {
        return GetItemRef() == null;
    }

    private ItemInvComp GetItemRef()
    {
        var item = slotRef.transform.GetComponentInChildren<ItemInvComp>();
        return item;
    }

    public void ClearSlot()
    {
        if(ItemOBJ != null)
        {
            Destroy(ItemOBJ.gameObject);
            ItemOBJ = null;
        }
    }
}
