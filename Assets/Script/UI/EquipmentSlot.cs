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

    //ตัวคลาสแม่จัดการ OnDrop ให้อยู่แล้ว ตัวนี้แค่มาเพิ่มเงื่อนไขการ Drop 
    protected override bool ValidateItem(ItemInvComp draggedItem)
    {
        if (!base.ValidateItem(draggedItem)) return false;

        bool pass = acceptableTag.All(tag => draggedItem.Item.itemSO.Tag.Contains(tag));
        return pass;
    }
}
