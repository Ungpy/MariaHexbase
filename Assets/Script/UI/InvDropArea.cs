using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class InvDropArea : UIComponent, IDropHandler
{
    //ไอเทมอะไร มาจากinvไหน
    public event Action<ItemInvComp> OnDropedItemComp;
    public void OnDrop(PointerEventData eventData)
    {
        if (!VerifyInput(eventData)) 
        {
            return;
        }
        HandleDropedInput(eventData);
    }

    protected virtual bool VerifyInput(PointerEventData eventData)  //ถ้าของที่มามีจริงแล้วก็เป็น InvitemComp
    {
        return eventData.pointerDrag != null && eventData.pointerDrag.TryGetComponent(out ItemInvComp item);
    }
    protected virtual void HandleDropedInput(PointerEventData eventData)
    {
        ItemInvComp draggedItem = eventData.pointerDrag.GetComponent<ItemInvComp>();
        OnDropedItemComp?.Invoke(draggedItem);
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
