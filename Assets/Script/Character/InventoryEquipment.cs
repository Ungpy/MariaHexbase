using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InventoryEquipment: MonoBehaviour, IInventoryBase
{
    private List<EEquipmentSlot> Valid_SLOT = new List<EEquipmentSlot> { EEquipmentSlot.Helmet, EEquipmentSlot.BodyArmour, EEquipmentSlot.Weapon, EEquipmentSlot.Boots, EEquipmentSlot.Relic };
    private Dictionary<EEquipmentSlot, List<EItemTag>> ValidTagInSlotDict = new Dictionary<EEquipmentSlot, List<EItemTag>>();
    private Dictionary<EEquipmentSlot, ItemInstance> _equipmentDict = new Dictionary<EEquipmentSlot, ItemInstance>();
    public Dictionary<EEquipmentSlot, ItemInstance> EquipmentDict => _equipmentDict;
    //BaseCharacter character = new BaseCharacter("InvEquipCharname");
    //public BaseCharacter Character => character;

    public event Action<EEquipmentSlot, ItemInstance> OnEquipmentChange;

    public event Action<ItemInstance> OnAddedItem;
    public event Action<ItemInstance> OnRemoveItem;

    private void Start()
    {
        SetupValidItemTagInSlot(EEquipmentSlot.Helmet, new List<EItemTag>{ EItemTag.Helmet } );
        SetupValidItemTagInSlot(EEquipmentSlot.BodyArmour, new List<EItemTag> { EItemTag.BodyArmour });
        SetupValidItemTagInSlot(EEquipmentSlot.Weapon, new List<EItemTag> { EItemTag.Weapon });
        SetupValidItemTagInSlot(EEquipmentSlot.Boots, new List<EItemTag> { EItemTag.Boots });
        SetupValidItemTagInSlot(EEquipmentSlot.Relic, new List<EItemTag> { EItemTag.Relic });
    }
    public bool SetEquipment(EEquipmentSlot SlotTag,ItemInstance item)
    {
        Debug.Log("EQINV setEQ");
        bool isSuccess = false;

        bool isSlotValid = Valid_SLOT.Contains(SlotTag);
        if (!isSlotValid)
        {
            Debug.Log("Target slot is not valid");
            return false;
            
        }

        bool isItemTagValid = ValidTagInSlotDict[SlotTag].All(tag => item.itemSO.Tag.Contains(tag));
        if (!isItemTagValid)
        {
            var missingTags = ValidTagInSlotDict[SlotTag].Where(tag => !item.itemSO.Tag.Contains(tag)); //มี not ! หน้า item.itemso
            Debug.Log($"Item '{item.itemSO.name}' Don't have Tags: {string.Join(", ", missingTags)}");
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

    public void SetupValidItemTagInSlot(EEquipmentSlot slotType, List<EItemTag> tagList)
    {
        ValidTagInSlotDict[slotType] = tagList;
    }
}
