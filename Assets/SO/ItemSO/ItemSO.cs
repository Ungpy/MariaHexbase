using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemSO", menuName = "Scriptable Objects/ItemSO")]
public class ItemSO : ScriptableObject
{
    [SerializeField] private string itemName;
    [SerializeField] private Sprite image;
    [SerializeField] private List<EItemTag> tag = new List<EItemTag>();

    public string ItemName => itemName;
    public Sprite Image => image;
    public List<EItemTag> Tag => tag;


}
