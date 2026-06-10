using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI; 

public class MainMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingsPanel;

    [Header("UI Controls")]
    public Slider volumeSlider; 

    private void Start()
    {
        
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }

        
        if (volumeSlider != null)
        {
            volumeSlider.value = AudioListener.volume;
        }
    }

    public void ClickPlay()
    {
        SceneManager.LoadScene(1);
    }

    public void ClickSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    public void ClickExit()
    {
        Application.Quit();
    }

 
    public void SetVolume(float newVolume)
    {
        
        AudioListener.volume = newVolume;
    }
}