using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

public class EquipmentSlot : ItemSlot
{
    [SerializeField] private EEquipmentSlot slotPosition;
    public EEquipmentSlot SlotPosition => slotPosition;
    [SerializeField] private List<EItemTag> acceptableTag = new List<EItemTag>();

    //public virtual event Action<EquipmentSlot, ItemInvComp> OnDropEquipment;
    //public override void OnDrop(PointerEventData eventData)
    //{
    //    if(eventData.pointerDrag.TryGetComponent(out ItemInvComp draggedItem))
    //    {
    //        //ก็คือ bool = ตัวListเงื่อนไข.All(tag => ตัวinput.Contains(tag)) เช็คเงื่อนไขว่ามี tag มั้ย 
    //        bool pass = acceptableTag.All(tag => draggedItem.Item.itemSO.Tag.Contains(tag));
    //        if (!pass) return;
    //        base.OnDrop(eventData);

    //        OnRecieveDropItem?.Invoke(this, draggedItem);
    //    }
    //}

    //ตัวคลาสแม่จัดการ OnDrop ให้อยู่แล้ว ตัวนี้แค่มาเพิ่มเงื่อนไขการ Drop 
    protected override bool ValidateItem(ItemInvComp draggedItem)
    {
        if (!base.ValidateItem(draggedItem))
        {
            return false;
        }

        bool pass = acceptableTag.All(tag => draggedItem.Item.itemSO.Tag.Contains(tag));

        Debug.Log("eiei" + pass);
        return pass;
    }
}
