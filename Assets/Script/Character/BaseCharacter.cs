using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.U2D;



[System.Serializable]
public class BaseCharacter
{
    [SerializeField] private int id = -1;
    [SerializeField] private string name = "Default name";
    public string Name => name;
    [SerializeField] private RaceSO race;
    [SerializeField] private Sprite sprite;
    public Sprite Sprite => sprite;
    [SerializeField] private ClassType classType = ClassType.none;

    [SerializeField] private int team = 0;
    public int Team { get => team; set { OnTeamChanged(); } }
    public event Action OnTeamChanged;

    //------------------------------------------------------------------------

    [SerializeField] private CharacterStats stats = new CharacterStats();
    public CharacterStats Stats => stats;

    //------------------------------------------------------------------------



    //------------------------------------------
    [SerializeField] private int currentExp;
    [SerializeField] private int capExp;
    [SerializeField] private int currentLevel;

    //---------------------------------------------------

    private Inventory _inventory;
    public Inventory Inventory => _inventory;
    private InventoryEquipment _invEquipment;
    public InventoryEquipment InvEquipment => _invEquipment;

    public BaseCharacter(string name)
    {
        this.name = name;
        Setup();
    }

    public BaseCharacter(int id, string name, ClassType classType, AttributeV2 attr)
    {
        this.id = id;
        this.name = name;
        this.classType = classType;
        this.stats.Attr = attr;
        Setup();
    }


    private void Setup()
    {
        Stats.Attr.OnSTRModify += (_) => RecalculateStatus();
        Stats.Attr.OnINTModify += (_) => RecalculateStatus();
        Stats.Attr.OnDEXModify += (_) => RecalculateStatus();
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

    private void RecalculateStatus()
    {
        stats.RecalculateStatus(race, currentLevel);
    }

    public bool TransferItem(IInventoryBase sourceInv, IInventoryBase desInv, ItemInstance item, EEquipmentSlot? targetSlot = null)
    {

        if (sourceInv == null || desInv == null || item == null)
        {
            Debug.LogWarning($"[TransferItem] Invalid null: sourceInv={sourceInv}, desInv={desInv}, item={item}");
            return false;
        }

        bool isItemAdded = false;
        bool isItemRemoved = false;

        if (desInv is InventoryEquipment inveq)
        {
            if (!targetSlot.HasValue || targetSlot == EEquipmentSlot.None)
            {
                return false;
            }

            if (!targetSlot.HasValue || targetSlot == EEquipmentSlot.None)
            {
                return false;
            }
            isItemAdded = inveq.SetEquipment(targetSlot.Value, item);
        }

        if (desInv is Inventory inv)
        {
            isItemAdded = inv.AddItem(item);
        }

        if (!isItemAdded)
        {
            Debug.LogWarning($"Item not Added: item = {item}");
            return false;
        }

        isItemRemoved = sourceInv.RemoveItem(item);

        if (!isItemRemoved)
        {
            Debug.LogWarning($"Item not Removed from source inv: item = {item}");
            desInv.RemoveItem(item); //Removed added item
            return false;
        }

        return true;
    }
}
