using UnityEngine;
using UnityEngine.Video; 
using UnityEngine.SceneManagement;

public class VideoTransition : MonoBehaviour
{
    public VideoPlayer myVideoPlayer;

    private void Start()
    {
        if (myVideoPlayer != null)
        {
            myVideoPlayer.loopPointReached += LoadNextScene;
        }
    }

    private void LoadNextScene(VideoPlayer vp)
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene + 1);
    }
}