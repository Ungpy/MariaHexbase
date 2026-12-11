using UnityEngine;

[CreateAssetMenu(fileName = "EquipmentSO", menuName = "Scriptable Objects/EquipmentSO")]
public class EquipmentSO : ScriptableObject
{
    [SerializeField] private int hp = 0;
    [SerializeField] private int mp = 0;
    [SerializeField] private int pAtk = 0;
    [SerializeField] private int mAtk = 0;
    [SerializeField] private int armour = 0;
    [SerializeField] private int speed = 0;

    public int HP => hp;
    public int MP => mp;
    public int PAtk => pAtk;
    public int MAtk => mAtk;
    public int Armour => armour;
    public int Speed => speed;

}
