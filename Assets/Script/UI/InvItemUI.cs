using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InvItemUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Image itemImg;
    RectTransform rectTransform;
    Canvas rootCanvas;

    public Transform newParent;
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
        itemImg = GetComponent<Image>();
        rectTransform = GetComponent<RectTransform>();
        rootCanvas = GetComponentInParent<Canvas>();
    }
    public void OnBeginDrag(PointerEventData eventData)
    {
        newParent = transform.parent; //ถ้าไม่มีที่ลงจะได้กลับมาที่เดิม

        gameObject.transform.SetParent(rootCanvas.transform); //จะได้ไม่โดน Element อื่นบัง
        gameObject.transform.SetAsLastSibling();

        gameObject.transform.position = eventData.position / rootCanvas.scaleFactor;

        itemImg.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        rectTransform.anchoredPosition += eventData.delta / rootCanvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData) //อันนี้จะทำงานหลักจากโค้ดของช่อง slot (โค้ดนั้นจะเปลี่ยนตัว newParent ให้)
    {
        transform.SetParent(newParent);
        rectTransform.anchoredPosition = Vector2.zero;
        itemImg.raycastTarget = true;
    }
}
