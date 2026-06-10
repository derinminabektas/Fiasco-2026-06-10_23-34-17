using UnityEngine;

public class StopOldMusic : MonoBehaviour
{
    private void Start()
    {
        
        MusicManager oldMusic = FindObjectOfType<MusicManager>();
        if (oldMusic != null)
        {
            Destroy(oldMusic.gameObject);
        }
    }
}