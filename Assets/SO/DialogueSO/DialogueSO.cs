using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueSO", menuName = "Scriptable Objects/DialogueSO")]
public class DialogueSO : ScriptableObject
{
    [SerializeField] public TextAsset dialogueDataText;
    [SerializeField] public int con_dayPassed;
    [SerializeField] public LocationSO con_location;
}
