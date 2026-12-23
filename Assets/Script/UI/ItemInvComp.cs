using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemInvComp : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] protected ItemSO itemSO;
    public ItemSO Item => itemSO;

    Image displayImg;
    RectTransform rectTransform;
    Canvas rootCanvas;

    [HideInInspector] public Transform newParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        if (itemSO)
        {
            displayImg.sprite = itemSO.Image;
        }
        else
        {
            displayImg.sprite = null;
        }
        
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        newParent = transform.parent; //ถ้าไม่มีที่ลงจะได้กลับมาที่เดิม

        gameObject.transform.SetParent(rootCanvas.transform); //จะได้ไม่โดน Element อื่นบัง
        gameObject.transform.SetAsLastSibling();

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
}
