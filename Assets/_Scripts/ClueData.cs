using UnityEngine;

[CreateAssetMenu(fileName = "NewClue", menuName = "DetectiveGame/Clue")]
public class ClueData : ScriptableObject
{
    public string clueName;
    public bool isFound = false;

    [TextArea]
    public string clueDescription;
}