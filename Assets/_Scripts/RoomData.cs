using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "New Room", menuName = "Detective Game/Room")]
public class RoomData : ScriptableObject
{
    public string roomName;
    public Sprite roomBackground;

    [Header("Notebook Data")]
    public bool isDiscovered = false; 


    [Header("Navigation")]
    public List<RoomData> connectedRooms;

    [Header("Characters in Room")]
  
    public List<CharacterConversation> charactersInRoom;
}