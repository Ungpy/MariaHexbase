using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEditor.Progress;

public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    [SerializeField] private ItemInvComp itemOBJ;
    [SerializeField] private GameObject slotRef;
    [SerializeField] private Image slotIMG;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        //slotImg = gameObject.GetComponent<Image>();
        
    }
    void Start()
    {

        Setup();
    }

    private void Setup()
    {
        slotRef = gameObject.transform.GetChild(0).gameObject;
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
    public virtual void OnDrop(PointerEventData eventData) //ทำงานร่วมกับ ItemInvComp น่าจะทำงานก่นอ OnEndDrag
    {

        if(eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out ItemInvComp draggedItem))
        {
            //Debug.Log("pass1");
            if (draggedItem.Item.itemSO.Tag.Contains(EItemTag.item) && IsEmpty())
            {
                //Debug.Log("pass2");
                draggedItem.newParent = slotRef.transform;
            }
        }
    }

    public bool IsEmpty()
    {
        return GetItemRef() == null;
    }

    private ItemInvComp GetItemRef()
    {
        //return slotRef.GetComponentInChildren<ItemInvComp>();
        var item = slotRef.transform.GetComponentInChildren<ItemInvComp>();
        //Debug.Log($"Slot: {gameObject.name} | Found Item: {(item != null ? item.name : "NULL")}");
        return item;
    }
}
