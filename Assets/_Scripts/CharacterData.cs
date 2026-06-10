using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "DetectiveGame/Character")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public bool isMet = false; 

    [Header("Notebook Info")]
    [TextArea] 
    public string knownInformation; 

  
}