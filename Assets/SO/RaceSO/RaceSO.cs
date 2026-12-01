using UnityEngine;

[CreateAssetMenu(fileName = "RaceSO", menuName = "Scriptable Objects/RaceSO")]
public class RaceSO : ScriptableObject
{
    [SerializeField] private string raceName;
    [SerializeField] private float hp_Multi;
    [SerializeField] private float mp_Multi;
    [SerializeField] private float patk_Multi;
    [SerializeField] private float matk_Multi;

    public string RaceName => raceName;
    public float HP_Multi => hp_Multi;
    public float MP_Multi => mp_Multi;
    public float PATK_Multi => patk_Multi;
    public float MATK_Multi => matk_Multi;
}
