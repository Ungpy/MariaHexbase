using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryEquipment: MonoBehaviour
{
    private List<EEquipmentSlot> Valid_SLOT = new List<EEquipmentSlot> { EEquipmentSlot.Helmet, EEquipmentSlot.BodyArmour, EEquipmentSlot.Weapon, EEquipmentSlot.Boots, EEquipmentSlot.Relic };

    private Dictionary<EEquipmentSlot, ItemInstance> EquipmentDict = new Dictionary<EEquipmentSlot, ItemInstance>();



    public event Action<EEquipmentSlot, ItemInstance> OnEquipmentChange;
    public bool SetEquipment(EEquipmentSlot SlotTag,ItemInstance item)
    {
        bool isSuccess = false;

        bool isValidSlot = Valid_SLOT.Contains(SlotTag);
        if (!isValidSlot)
        {
            Debug.Log("Target slot is not valid");
            return false;
            
        }

        EquipmentDict[SlotTag] = item;
        isSuccess = true;

        OnEquipmentChange?.Invoke(SlotTag, item);

        return isSuccess;
    }
}
