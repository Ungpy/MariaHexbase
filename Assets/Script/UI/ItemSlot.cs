using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemSlot : UIComponent, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField] private ItemInvComp itemOBJ;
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
        itemOBJ = GetItemRef();

        if (!slotIMG) Debug.LogError("slotIMG is null");

        if (itemOBJ != null)
        {
            if(itemOBJ.Item == null)
            {
                Destroy(itemOBJ);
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

    public event Action<ItemSlot , ItemInvComp> OnRecieveDropItem;
    public virtual void OnDrop(PointerEventData eventData) //ทำงานร่วมกับ ItemInvComp น่าจะทำงานก่นอ OnEndDrag
    {
        if(eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out ItemInvComp draggedItem)) //ถ้า pointer ลากตัว ItemInvComp มาจริงๆ
        {
            if(ValidateItem(draggedItem))
            {
                OnRecieveDropItem?.Invoke(this ,draggedItem);
            }
        }
    }

    protected virtual bool ValidateItem(ItemInvComp draggedItem)
    {
        //Debug.Log("Bawseclass validate" + draggedItem.Item.itemSO.Tag.Contains(EItemTag.item) + "  " + IsEmpty());
        return draggedItem.Item.itemSO.Tag.Contains(EItemTag.item) && IsEmpty();
    }

    public void ApplyDropResult(bool isValid, ItemInvComp draggedItem)
    {
        if (!isValid)
        {
            draggedItem.NewParent = draggedItem.NewParent;
        }
        else
        {
            draggedItem.NewParent = slotRef.transform;
        }


    }

    public bool IsEmpty()
    {
        return GetItemRef() == null;
    }

    private ItemInvComp GetItemRef()
    {
        var item = slotRef.transform.GetComponentInChildren<ItemInvComp>();
        //Debug.Log($"Slot: {gameObject.name} | Found Item: {(item != null ? item.name : "NULL")}");

        return item;
    }
}
