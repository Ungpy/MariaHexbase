using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "TileSO", menuName = "Scriptable Objects/TileSO")]
public class TileSO : ScriptableObject
{
    [SerializeField] string tileName = "tilename";
    [SerializeField] Sprite image;
    [SerializeField] Color color;

}
