using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
    private Image slotImg;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        slotImg = gameObject.GetComponent<Image>();
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        slotImg.color = Color.yellow;
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        slotImg.color = Color.white;
    }
    public virtual void OnDrop(PointerEventData eventData)
    {

        if(eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out InvItemUI draggedItem))
        {
            InvItemUI currentItemInSlot = this.gameObject.GetComponentInChildren<InvItemUI>();
            if (currentItemInSlot == null)
            {
                draggedItem.newParent = gameObject.transform;
            }
        }
    }
}
