using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.Progress;

public class InvEquipmentUI : InventoryUI, IInventoryBaseUI
{
    //[SerializeField] private EquipmentSO equipment;
    [SerializeField] EquipmentSlot HelmetSL;
    [SerializeField] EquipmentSlot BodySL;
    [SerializeField] EquipmentSlot WeaponSL;
    [SerializeField] EquipmentSlot RelicSL;
    [SerializeField] EquipmentSlot BootsSL;

    [SerializeField] InventoryEquipment invEquipment = new InventoryEquipment();
    public override IInventoryBase Inventory => invEquipment;
    //BaseCharacter character;
    //BaseCharacter IInventoryBaseUI.Character => character;
    //[SerializeField] ItemInvComp ItemInvComp_PREFAB;



    private readonly Dictionary<EEquipmentSlot, EquipmentSlot> SLOT_DICT = new Dictionary<EEquipmentSlot, EquipmentSlot>();

    void Start()
    {
        SLOT_DICT[EEquipmentSlot.Helmet] = HelmetSL;
        SLOT_DICT[EEquipmentSlot.BodyArmour] = BodySL;
        SLOT_DICT[EEquipmentSlot.Weapon] = WeaponSL;
        SLOT_DICT[EEquipmentSlot.Relic] = RelicSL;
        SLOT_DICT[EEquipmentSlot.Boots] = BootsSL;

        foreach (var slot in SLOT_DICT.Values)
        {
            Debug.Log(slot.name);
            BindSlot(slot);
        }

        invEquipment.OnEquipmentChange += (_, _) => RefreshUI();
        
    }

    void BindSlot(EquipmentSlot slotEQ)
    {
        slotEQ.OnRecieveDropItem += CallCharacterTransferItem;
        slotEQ.OnBeingDestroy += UnbindSlot;
    }
    void UnbindSlot(UIComponent slot)
    {
        if (!(slot is EquipmentSlot slotEQ)) return;
        slotEQ.OnRecieveDropItem -= CallCharacterTransferItem;
        slotEQ.OnBeingDestroy -= UnbindSlot;
    }


    //private void AssignToEquip(ItemInstance equipment, EEquipmentSlot slotType)
    //{
    //    bool isSuccess = false;
    //    //if (!(slot is EquipmentSlot sloteq) || sloteq == null) return;
    //    isSuccess = invEquipment.SetEquipment(sloteq.SlotPosition, equipment);
    //    Debug.Log("AssignToEquip : " + isSuccess);
    //    //sloteq.ApplyDropResult(isSuccess, equipment);  //เปลี่ยน item ใน ui แบบ slot นั้นๆอันเดียว
    //    RefreshUI(); // เปลี่ยน item ใน ui แบบทุก slot อ้างอิงตาม invEQ
    //}

    private void CallCharacterTransferItem(ItemInstance equipment, IInventoryBase inveq, ItemSlot slot)
    {
        if (!(slot is EquipmentSlot slotEq) || slotEq == null) return;

        Debug.Log(
            $"[EquipDropCheck] sourceInv={inveq?.ToString() ?? "NULL"} | " +
            $"desInv={this.invEquipment?.ToString() ?? "NULL"} | " +
            $"item={equipment?.ToString() ?? "NULL"} | " +
            $"slot={slotEq?.SlotPosition.ToString() ?? "NULL"}"
        );
        bool isSuccess = character.TransferItem(inveq, this.invEquipment, equipment, slotEq.SlotPosition);
        if (!isSuccess) return;
        Debug.Log("AssignToEquip : " + isSuccess);
        //RefreshUI();
    }

    public override void RefreshUI()
    {
        Debug.Log("RefreshUI");
        foreach (var slotType in SLOT_DICT.Keys)
        {
            if (!invEquipment.EquipmentDict.ContainsKey(slotType) || invEquipment.EquipmentDict[slotType] == null) //ถ้าใน inv ช่องนั้นไม่มีของ
            {

                SLOT_DICT[slotType].ClearSlot();
                //Debug.Log(slotType.ToString() + " slot : Clear");
                continue;
            }
            else
            {
                CreateInvItemComp(SLOT_DICT[slotType], invEquipment.EquipmentDict[slotType]);
            }
            

            //ItemInvComp invComp = Instantiate(ItemInvComp_PREFAB);
            //invComp.Item = invEquipment.EquipmentDict[slotType];
            //SLOT_DICT[slotType]. = invEquipment.EquipmentDict[slotType]
        }
    }
}

//public struct STEqupmentSlot
//{
    
//}
