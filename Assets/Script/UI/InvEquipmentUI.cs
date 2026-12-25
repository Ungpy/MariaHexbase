using System.Collections.Generic;
using UnityEngine;

public class InvEquipmentUI : BaseUI
{
    //[SerializeField] private EquipmentSO equipment;
    [SerializeField] EquipmentSlot HelmetSL;
    [SerializeField] EquipmentSlot BodySL;
    [SerializeField] EquipmentSlot WeaponSL;
    [SerializeField] EquipmentSlot RelicSL;
    [SerializeField] EquipmentSlot BootsSL;

    [SerializeField] InventoryEquipment invEquipment ;

    private readonly Dictionary<EItemTag, EquipmentSlot> SLOT_DICT = new Dictionary<EItemTag, EquipmentSlot>();

    void Start()
    {
        SLOT_DICT[EItemTag.Helmet] = HelmetSL;
        SLOT_DICT[EItemTag.BodyArmour] = BodySL;
        SLOT_DICT[EItemTag.Weapon] = WeaponSL;
        SLOT_DICT[EItemTag.Relic] = RelicSL;
        SLOT_DICT[EItemTag.Boots] = BootsSL;

        foreach (var slot in SLOT_DICT.Values)
        {
            Debug.Log(slot.name);
            slot.OnRecieveDropItem += AssignToEquip;
        }
    }

    private void AssignToEquip(ItemSlot slot, ItemInvComp equipment)
    {
        bool isSuccess = false;
        EquipmentSlot slotEQ = slot as EquipmentSlot;
        if (slotEQ != null)
        {
            isSuccess = invEquipment.SetEquipment(slotEQ.SlotPosition, equipment.Item);
        }

        Debug.Log("AssignToEquip : " + isSuccess);

        slotEQ.ApplyDropResult(isSuccess, equipment);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}

public struct STEqupmentSlot
{
    
}
