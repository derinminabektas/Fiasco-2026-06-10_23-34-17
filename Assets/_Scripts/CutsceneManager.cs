using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

[System.Serializable]
public struct CutsceneFrame
{
    public Sprite backgroundImage;
    public Sprite characterImage; 
    [TextArea(3, 5)]
    public string dialogueText;
}

public class CutsceneManager : MonoBehaviour
{
    [Header("UI Connections")]
    public Image backgroundDisplay;
    public Image characterDisplay;        
    public GameObject dialogueBoxObject;
    public TextMeshProUGUI dialogueTextDisplay;

    [Header("Cutscene Timeline")]
    public List<CutsceneFrame> frames;

    private int currentFrameIndex = 0;

    private void Start()
    {
        if (frames.Count > 0) ShowFrame();
    }

    public void OnScreenClicked()
    {
        currentFrameIndex++;

        if (currentFrameIndex < frames.Count)
        {
            ShowFrame();
        }
        else
        {
            int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;
            SceneManager.LoadScene(nextSceneIndex);
        }
    }

    private void ShowFrame()
    {
        CutsceneFrame frame = frames[currentFrameIndex];

        if (frame.backgroundImage != null) backgroundDisplay.sprite = frame.backgroundImage;

     
        if (characterDisplay != null)
        {
            if (frame.characterImage != null)
            {
             
                characterDisplay.gameObject.SetActive(true);
                characterDisplay.sprite = frame.characterImage;
            }
            else
            {
                
                characterDisplay.gameObject.SetActive(false);
            }
        }

      
        if (dialogueBoxObject != null && dialogueTextDisplay != null)
        {
            if (string.IsNullOrWhiteSpace(frame.dialogueText))
            {
                dialogueBoxObject.SetActive(false);
            }
            else
            {
                dialogueBoxObject.SetActive(true);
                dialogueTextDisplay.text = frame.dialogueText;
            }
        }
    }
}