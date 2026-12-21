using UnityEngine;

[CreateAssetMenu(fileName = "SkillSO", menuName = "Scriptable Objects/SkillSO")]
public class SkillSO : ScriptableObject
{
    [SerializeField] private int health = 0;
    [SerializeField] private int mana = 0;
    [SerializeField] private int ap = 0;
    [SerializeField] private int range = 0;
    [SerializeField] private ESkillTarget targetType = ESkillTarget.none;
    [SerializeField] private ETargetSearchType searchType = ETargetSearchType.FullCircle;
    public int Health
    {
        get => health;
        set { health = value; }
    }
    public int Mana
    {
        get => mana;
        set { mana = value; }
    }
    public int Ap
    {
        get => ap;
        set { ap = value; }
    }
    public int Range
    {
        get => range;
        set { range = value; }
    }
    public ESkillTarget TargetType => targetType;

    //public SkillSO()
    //{

    //}
    //public SkillSO(int hp, int mana, int ap)
    //{
    //    this.health = hp;
    //    this.mana = mana;
    //    this.ap = ap;
    //}
}
