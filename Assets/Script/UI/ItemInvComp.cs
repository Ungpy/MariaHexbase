using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInvComp : UIComponent, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //[SerializeField] protected ItemSO itemSO;
    [SerializeField] private ItemInstance item;
    public ItemInstance Item
    {
        get => item;
        set
        {
            SetNewItem(value);
        }
    }
    //public ItemSO Item => itemSO;

    Image displayImg;
    RectTransform rectTransform;
    Canvas rootCanvas;

    [SerializeField] private IInventoryBase currentInv;
    public IInventoryBase CurrentInv { get => currentInv; set { currentInv = value; } }
    [HideInInspector] private Transform newParent;
    public Transform NewParent { get => newParent; 
        set
        {
            SetNewSlotParent(value);
        }
    }
    private bool IsfindNewParent = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ถ้าตัวเองไม่มีข้อมู,ก็ทำลายตัวเองทิ้งซะ
        if (item != null && item.itemSO == null)
        {
            Destroy(this.gameObject);
        }
    }
    // Update is called once per frame
    void Update()
    {

    }
    private void Awake()
    {
        displayImg = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();

        SetNewItem(item);


    }
    private void SetNewItem(ItemInstance newItem)
    {
        item = newItem;
        if (item != null && item.itemSO != null)
        {
            displayImg.sprite = item.itemSO.Image;
        }
        else
        {
            displayImg.sprite = null;
        }
    }


    //------------------Dragging Area ---------------------------------
    public event Action<ItemInvComp> OnBeginDragEV;

    public void OnBeginDrag(PointerEventData eventData)
    {
        newParent = transform.parent; //ถ้าไม่มีที่ลงจะได้กลับมาที่เดิม

        //จะได้ไม่โดน Element อื่นบัง
        OnBeginDragEV?.Invoke(this);

        gameObject.transform.position = eventData.position / rootCanvas.scaleFactor;

        displayImg.raycastTarget = false;

        IsfindNewParent = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData) //อันนี้จะทำงานหลังจากโค้ดของช่อง slot (โค้ดนั้นจะเปลี่ยนตัว newParent ให้)
    {
        //ถ้ามี parent ใหม่ก็ไปตรงนั้น ไม่เจอก็ลบทิ้ง
        //SetNewSlotParent(newParent);
        if (IsfindNewParent)
        {
            //Destroy(this.gameObject);
        }
        else
        {
            SetNewSlotParent(newParent);
        }

        displayImg.raycastTarget = true;


    }
    public void SetNewSlotParent(Transform targetParent)
    {
        newParent = targetParent;
        transform.SetParent(newParent);
        rectTransform.anchoredPosition = Vector2.zero;

        IsfindNewParent = true;
    }

    public void DenialDrop(string callerText = null)
    {
        Debug.Log(callerText + " Denial Drop");
        SetNewSlotParent(newParent);
    }
    public void AcceptDrop(string callerText = null)
    {
        Debug.Log(callerText + " Accept Drop");
        IsfindNewParent = true;
        Destroy(this.gameObject);
    } 
}
