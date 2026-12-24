using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CharacterGear
{
    private List<EItemTag> ALLOWED_TAG = new List<EItemTag> { EItemTag.Helmet, EItemTag.BodyArmour, EItemTag.Weapon, EItemTag.Boots, EItemTag.Relic };
    private Dictionary<EItemTag, ItemInstance> EquipmentDict = new Dictionary<EItemTag, ItemInstance>();



    public event Action<EItemTag> OnEquipmentChange;
    public bool SetEquipment(EItemTag EquipmentTag,ItemInstance item)
    {
        bool isSuccess = false;

        bool isAllowedTag = ALLOWED_TAG.Contains(EquipmentTag);
        if (!isAllowedTag)
        {
            return false;
        }


        EquipmentDict[EquipmentTag] = item;
        isSuccess = true;

        OnEquipmentChange?.Invoke(EquipmentTag);

        return isSuccess;
    }
}
