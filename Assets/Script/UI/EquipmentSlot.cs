using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : ItemSlot
{
    [SerializeField] private BaseCharacter character;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void OnDrop(PointerEventData eventData)
    {
        if(eventData.pointerDrag.TryGetComponent(out ItemInvComp draggedItem) && draggedItem.Item.Tag.Contains(EItemTag.Equipment))
        {
            base.OnDrop(eventData);
        }
    }
}
