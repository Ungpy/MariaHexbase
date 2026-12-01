using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogueListSO", menuName = "Scriptable Objects/DialogueListSO")]
public class DialogueListSO : ScriptableObject
{
    public Dictionary<string, TextAsset> DialogueDict = new Dictionary<string, TextAsset>();

}
