using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInvComp : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    //[SerializeField] protected ItemSO itemSO;
    [SerializeField] private ItemInstance item;
    public ItemInstance Item {get => item; 
        set 
        {
            SetNewItem(value);
        } 
    }
    //public ItemSO Item => itemSO;

    Image displayImg;
    RectTransform rectTransform;
    Canvas rootCanvas;

    [HideInInspector] public Transform newParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //ถ้าตัวเองไม่มีข้อมู,ก็ทำลายตัวเองทิ้งซะ
        if(item != null && item.itemSO == null)
        {
            DestroySelf();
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
    public event Action<ItemInvComp> OnDestroy;
    public void OnBeginDrag(PointerEventData eventData)
    {
        newParent = transform.parent; //ถ้าไม่มีที่ลงจะได้กลับมาที่เดิม

        //จะได้ไม่โดน Element อื่นบัง
        OnBeginDragEV?.Invoke(this);

        //GoesOnTop(gameObject);
        //gameObject.transform.SetParent(rootCanvas.transform); 
        //gameObject.transform.SetAsLastSibling();

        gameObject.transform.position = eventData.position / rootCanvas.scaleFactor;

        displayImg.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData) //อันนี้จะทำงานหลักจากโค้ดของช่อง slot (โค้ดนั้นจะเปลี่ยนตัว newParent ให้)
    {
        transform.SetParent(newParent);
        rectTransform.anchoredPosition = Vector2.zero;
        displayImg.raycastTarget = true;
    }

    public void DestroySelf()
    {
        OnDestroy?.Invoke(this);
        Destroy(this.gameObject);
    }
}
