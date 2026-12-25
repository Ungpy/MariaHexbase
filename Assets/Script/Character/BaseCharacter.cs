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
    [SerializeField] private AttributeV2 attr = new AttributeV2();
    public AttributeV2 Attr => attr;
    [SerializeField] private int team = 0;
    public int Team { get => team; set { OnTeamChanged(); } }
    public event Action OnTeamChanged;

    //[SerializeField] private AttributeData attr = new AttributeData(10f, 10f, 10f, 10f, 10f);

    //------------------------------------------------------------------------

    [SerializeField] private StatData health = new StatData();
    [SerializeField] private StatData mana = new StatData();
    [SerializeField] private int pAtk = 0;
    [SerializeField] private int mAtk = 0;
    [SerializeField] private StatData stamina = new StatData();
    [SerializeField] private StatData mood = new StatData();
    [SerializeField] private StatData ap = new StatData(2,2);

    public StatData Health => health;
    public StatData Mana => mana;
    public StatData Stamina => stamina;
    public StatData Mood => mood;
    public int PAtk => pAtk;
    public int MAtk => mAtk;
    public StatData AP => ap;

    //------------------------------------------
    [SerializeField] private int currentExp;
    [SerializeField] private int capExp;
    [SerializeField] private int currentLevel;

    //---------------------------------------------------

    private Inventory _inventory;
    public Inventory Inventory => _inventory;
    private InventoryEquipment _gears;
    public InventoryEquipment Gears => _gears;


    public BaseCharacter(int id, string name, ClassType classType, AttributeV2 attr)
    {
        this.id = id;
        this.name = name;
        this.classType = classType;
        this.attr = attr;
        Setup();
    }
    public BaseCharacter(string name)
    {
        this.name = name;
        Setup();
    }

    private void Setup()
    {
        attr.OnSTRModify += (_) => RecalculateStatus();
        attr.OnINTModify += (_) => RecalculateStatus();
        attr.OnDEXModify += (_) => RecalculateStatus();
    }

    //+++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++++

    private void RecalculateStatus()
    {
        Debug.Log("RecalStats");
        health.SetMaxValue(Mathf.RoundToInt(attr.STR * race.HP_Multi + (currentLevel * race.HP_Multi * 0.2f)));
        mana.SetMaxValue(Mathf.RoundToInt(attr.INT * race.MP_Multi + (currentLevel * race.MP_Multi * 0.2f)));
        pAtk = Mathf.RoundToInt( ((attr.STR / 2) + (attr.DEX / 5)) * race.PATK_Multi + (currentLevel * race.PATK_Multi * 0.2f));
        mAtk = Mathf.RoundToInt( ((attr.INT / 2) + (attr.DEX / 5)) * race.MATK_Multi + (currentLevel * race.MATK_Multi * 0.2f));

    }

    
}

public enum AttributeType { HP, MDamage, PDamage, Speed, Armour }


[System.Serializable]
public class AttributeV2
{
    private int strength = 0;
    private int intelligence = 0;
    private int dexterity = 0;

    public int STR => strength;
    public int INT => intelligence;
    public int DEX => dexterity;

    public event Action<int> OnSTRModify;
    public event Action<int> OnINTModify;
    public event Action<int> OnDEXModify;

    public int Modify(EAttributeV2 attr, int Value)
    {
        switch (attr)
        {
            case EAttributeV2.STR:
                strength += Value;
                if (OnSTRModify != null)
                {
                    OnSTRModify(strength);
                }
                return strength;

            case EAttributeV2.INT:
                intelligence += Value;
                if (OnINTModify != null)
                {
                    OnINTModify(intelligence);
                }
                return intelligence;

            case EAttributeV2.DEX:
                dexterity += Value;
                if (OnDEXModify != null)
                {
                    OnDEXModify(dexterity);
                }
                return dexterity;

            default:
                Debug.LogWarning("Modify AttributeV2 Has no Enum type");
                return 0;

        }
    }
}



[System.Serializable]
public class AttributeData
{
    public float health = 0f; 
    public float pDamage = 0f;
    public float mDamage = 0f;
    public float speed = 0f;
    public float armour = 0f;

        //ตรงนี้คือ constructor มันจะไป assign ค่าให้ struct อัตโนมันตอนเราสร้าง Stat(1,2,1,2,1) งี้
    public AttributeData(float health, float PDamage, float MDamage, float Speed, float Armour)
    {
        this.health = health;
        this.pDamage = PDamage;
        this.mDamage = MDamage;
        this.speed = Speed;
        this.armour = Armour;
    }
    public AttributeData(AttributeData clone)
    {
        this.health = clone.health;
        this.pDamage = clone.pDamage;
        this.mDamage = clone.mDamage;
        this.speed = clone.speed;
        this.armour = clone.armour;
    }

    public float Get(AttributeType type)
    {
        return type switch
        {
            AttributeType.HP => health,
            AttributeType.PDamage => pDamage,
            AttributeType.MDamage => mDamage,
            AttributeType.Speed => speed,
            AttributeType.Armour => armour,
            _ => 0
        };
    }
    public void Set(AttributeType type, float value)
    {
        switch (type)
        {
            case AttributeType.HP: health = value; break;
            case AttributeType.PDamage: pDamage = value; break;
            case AttributeType.MDamage: mDamage = value; break;
            case AttributeType.Speed: speed = value; break;
            case AttributeType.Armour: armour = value; break;
        }
    }
}

[System.Serializable]
public class StatData
{
    [SerializeField] private int current = 0;
    [SerializeField] private int max = 0;

    public int Current => current;
    public int Max => max;
    public event Action OnValueChanged;
    public event Action<int> OnCurrentChanged;
    public event Action<int> OnMaxChanged;

    public StatData()
    {

    }

    public StatData(int current, int max)
    {
        this.current = current;
        this.max = max;
    }


    public void ModifyValue(int amount)
    {
        //Debug.Log("ModifyValue a:" + amount + " c:" + current);
        current = Mathf.Clamp(current + amount, 0, max);
        OnCurrentChanged?.Invoke(current);
        OnValueChanged?.Invoke();
    }

    public void SetMaxValue(int amount)
    {
        max = Mathf.Max(0, amount);
        if (current > max)
        {
            current = max;
        }
        OnMaxChanged?.Invoke(max);
        OnValueChanged?.Invoke();
    }
}

