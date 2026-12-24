using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : ItemSlot
{
    [SerializeField] private List<EItemTag> acceptableTag = new List<EItemTag>();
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
        if(eventData.pointerDrag.TryGetComponent(out ItemInvComp draggedItem))
        {
            //ก็คือ bool = ตัวListเงื่อนไข.All(tag => ตัวinput.Contains(tag)) เช็คเงื่อนไขว่ามี tag มั้ย 
            bool pass = acceptableTag.All(tag => draggedItem.Item.itemSO.Tag.Contains(tag));
            if (!pass) return;
            base.OnDrop(eventData);
        }
    }
}
