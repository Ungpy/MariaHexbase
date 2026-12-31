using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryEquipment: MonoBehaviour, IInventoryBase
{
    private List<EEquipmentSlot> Valid_SLOT = new List<EEquipmentSlot> { EEquipmentSlot.Helmet, EEquipmentSlot.BodyArmour, EEquipmentSlot.Weapon, EEquipmentSlot.Boots, EEquipmentSlot.Relic };

    private Dictionary<EEquipmentSlot, ItemInstance> _equipmentDict = new Dictionary<EEquipmentSlot, ItemInstance>();
    public Dictionary<EEquipmentSlot, ItemInstance> EquipmentDict => _equipmentDict;
    //BaseCharacter character = new BaseCharacter("InvEquipCharname");
    //public BaseCharacter Character => character;

    public event Action<EEquipmentSlot, ItemInstance> OnEquipmentChange;

    public event Action<ItemInstance> OnAddedItem;
    public event Action<ItemInstance> OnRemoveItem;


    public bool SetEquipment(EEquipmentSlot SlotTag,ItemInstance item)
    {
        bool isSuccess = false;

        bool isValidSlot = Valid_SLOT.Contains(SlotTag);
        if (!isValidSlot)
        {
            Debug.Log("Target slot is not valid");
            return false;
            
        }

        _equipmentDict[SlotTag] = item;
        isSuccess = true;

        OnEquipmentChange?.Invoke(SlotTag, item);

        return isSuccess;
    }

    public bool RemoveItem(ItemInstance item)
    {
        //Debug.Log("InventoryEq RemoveItem");
        foreach (var equip in _equipmentDict)
        {
            if(equip.Value == item)
            {
                //Debug.Log("InventoryEq RemoveItem Step2");
                EEquipmentSlot slot = equip.Key;
                _equipmentDict.Remove(slot);
                OnEquipmentChange?.Invoke(slot, null);
                return true;
            }
        }
        return false;
    }
}
