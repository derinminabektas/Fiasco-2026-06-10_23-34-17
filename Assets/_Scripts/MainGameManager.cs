using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public struct DialogueChoice
{
    public string buttonText;
    public List<CutsceneFrame> responseFrames;
}

[System.Serializable]
public struct CharacterConversation
{
    public string characterName;
    public List<CutsceneFrame> openingFrames;
    public List<DialogueChoice> playerResponses;
    public List<CutsceneFrame> closingFrames;
}

[System.Serializable]
public struct MapNode
{
    public RoomData room;
    public GameObject mapPieceUI;
}

[System.Serializable]
public struct ClueNode
{
    public string clueID;
    public GameObject clueUI;
    public bool hasFound;
}

public class MainGameManager : MonoBehaviour
{
    [Header("Starting Data")]
    public RoomData startingRoom;
    private RoomData currentRoom;

    [Header("Core UI Connections")]
    public Image roomBackgroundImage;
    public Image characterDisplay;
    public GameObject dialoguePanel;
    public TextMeshProUGUI dialogueText;
    public GameObject actionMenuPanel;
    public GameObject selectionPanel;
    public GameObject notebookIcon;
    public GameObject listButtonPrefab;

    [Header("Notebook UI Layout")]
    public GameObject notebookPanel;
    public GameObject[] notebookPages; 

    [Header("Murder Board Link")]
    public MurderBoard boardManager;

    [Header("Mansion Dynamic Map (Page 1)")]
    public List<MapNode> mansionMapNodes;

    [Header("Clue Notebook Grid (Page 3)")]
    public List<ClueNode> evidenceClues;

    [Header("Intro Cutscene (Alfred)")]
    public List<CutsceneFrame> introOpeningFrames;
    public List<DialogueChoice> introChoices;
    public List<CutsceneFrame> introClosingFrames;

    private enum GameState { PlayingOpening, WaitingForChoice, PlayingResponse, PlayingClosing, FreeRoam }
    private GameState currentState;

    private int currentFrameIndex = 0;
    private List<CutsceneFrame> currentActiveList;

    private List<CutsceneFrame> activeOpening;
    private List<DialogueChoice> activeChoices;
    private List<CutsceneFrame> activeClosing;

    private int currentNotebookPageIndex = 0;

    private void Start()
    {
        currentRoom = startingRoom;

        actionMenuPanel.SetActive(false);
        selectionPanel.SetActive(false);
        notebookIcon.SetActive(false);
        notebookPanel.SetActive(false);

        activeOpening = introOpeningFrames;
        activeChoices = introChoices;
        activeClosing = introClosingFrames;

        StartConversation();
    }


    private void StartConversation()
    {
        dialoguePanel.SetActive(true);
        actionMenuPanel.SetActive(false);
        notebookIcon.SetActive(false);
        selectionPanel.SetActive(false);

        currentState = GameState.PlayingOpening;
        currentActiveList = activeOpening;
        currentFrameIndex = 0;

        if (currentActiveList.Count > 0) ShowCurrentFrame();
        else AdvanceState();
    }

    public void OnScreenClicked()
    {
        if (currentState == GameState.WaitingForChoice || currentState == GameState.FreeRoam || !dialoguePanel.activeInHierarchy)
            return;

        currentFrameIndex++;
        ShowCurrentFrame();
    }

    private void ShowCurrentFrame()
    {
        if (currentFrameIndex >= currentActiveList.Count)
        {
            AdvanceState();
            return;
        }

        CutsceneFrame frame = currentActiveList[currentFrameIndex];
        dialogueText.text = frame.dialogueText;

        if (characterDisplay != null)
        {
            if (frame.characterImage != null)
            {
                characterDisplay.gameObject.SetActive(true);
                characterDisplay.sprite = frame.characterImage;
            }
            else characterDisplay.gameObject.SetActive(false);
        }

        if (frame.backgroundImage != null && roomBackgroundImage != null)
        {
            roomBackgroundImage.sprite = frame.backgroundImage;
        }
    }

    private void AdvanceState()
    {
        if (currentState == GameState.PlayingOpening)
        {
            if (activeChoices.Count > 0) ShowChoices();
            else
            {
                currentState = GameState.PlayingClosing;
                currentActiveList = activeClosing;
                currentFrameIndex = 0;

                if (currentActiveList.Count > 0) ShowCurrentFrame();
                else AdvanceState();
            }
        }
        else if (currentState == GameState.PlayingResponse)
        {
            currentState = GameState.PlayingClosing;
            currentActiveList = activeClosing;
            currentFrameIndex = 0;

            if (currentActiveList.Count > 0) ShowCurrentFrame();
            else AdvanceState();
        }
        else if (currentState == GameState.PlayingClosing)
        {
            currentState = GameState.FreeRoam;
            dialoguePanel.SetActive(false);
            if (characterDisplay != null) characterDisplay.gameObject.SetActive(false);

            notebookIcon.SetActive(true);
            actionMenuPanel.SetActive(true);
        }
    }

    private void ShowChoices()
    {
        currentState = GameState.WaitingForChoice;
        selectionPanel.SetActive(true);
        dialogueText.text = "...";

        foreach (Transform child in selectionPanel.transform) Destroy(child.gameObject);

        for (int i = 0; i < activeChoices.Count; i++)
        {
            int choiceIndex = i;
            GameObject btn = Instantiate(listButtonPrefab, selectionPanel.transform);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = activeChoices[choiceIndex].buttonText;
            btn.GetComponent<Button>().onClick.AddListener(() => ContinueAfterChoice(choiceIndex));
        }
    }

    private void ContinueAfterChoice(int choiceIndex)
    {
        foreach (Transform child in selectionPanel.transform) Destroy(child.gameObject);
        selectionPanel.SetActive(false);

        currentState = GameState.PlayingResponse;
        currentActiveList = activeChoices[choiceIndex].responseFrames;
        currentFrameIndex = 0;

        if (currentActiveList.Count > 0) ShowCurrentFrame();
        else AdvanceState();
    }


    public void OpenNavigationMenu()
    {
        if (currentState != GameState.FreeRoam) return;
        actionMenuPanel.SetActive(false);
        foreach (Transform child in selectionPanel.transform) Destroy(child.gameObject);
        selectionPanel.SetActive(true);

        foreach (RoomData connectedRoom in currentRoom.connectedRooms)
        {
            GameObject btn = Instantiate(listButtonPrefab, selectionPanel.transform);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = connectedRoom.roomName;
            RoomData destination = connectedRoom;
            btn.GetComponent<Button>().onClick.AddListener(() => TravelToRoom(destination));
        }

        GameObject cancelBtn = Instantiate(listButtonPrefab, selectionPanel.transform);
        cancelBtn.GetComponentInChildren<TextMeshProUGUI>().text = "Cancel";
        cancelBtn.GetComponent<Button>().onClick.AddListener(() => {
            selectionPanel.SetActive(false);
            actionMenuPanel.SetActive(true);
        });
    }

    private void TravelToRoom(RoomData destination)
    {
        currentRoom = destination;
        if (currentRoom.roomBackground != null) roomBackgroundImage.sprite = currentRoom.roomBackground;

        currentRoom.isDiscovered = true;

        selectionPanel.SetActive(false);
        actionMenuPanel.SetActive(true);
    }

    public void OpenTalkMenu()
    {
        if (currentState != GameState.FreeRoam) return;
        actionMenuPanel.SetActive(false);
        foreach (Transform child in selectionPanel.transform) Destroy(child.gameObject);
        selectionPanel.SetActive(true);

        foreach (CharacterConversation chara in currentRoom.charactersInRoom)
        {
            GameObject btn = Instantiate(listButtonPrefab, selectionPanel.transform);
            btn.GetComponentInChildren<TextMeshProUGUI>().text = chara.characterName;
            CharacterConversation selectedChara = chara;
            btn.GetComponent<Button>().onClick.AddListener(() => StartCharacterConversation(selectedChara));
        }

        GameObject cancelBtn = Instantiate(listButtonPrefab, selectionPanel.transform);
        cancelBtn.GetComponentInChildren<TextMeshProUGUI>().text = "Cancel";
        cancelBtn.GetComponent<Button>().onClick.AddListener(() => {
            selectionPanel.SetActive(false);
            actionMenuPanel.SetActive(true);
        });
    }

    private void StartCharacterConversation(CharacterConversation character)
    {
        activeOpening = character.openingFrames;
        activeChoices = character.playerResponses;
        activeClosing = character.closingFrames;
        StartConversation();
    }


    public void OpenNotebook()
    {
        if (currentState != GameState.FreeRoam) return;

        actionMenuPanel.SetActive(false);
        notebookPanel.SetActive(true);
        currentNotebookPageIndex = 0;
        UpdateNotebookView();

        foreach (MapNode node in mansionMapNodes)
        {
            if (node.room != null && node.mapPieceUI != null)
            {
                node.mapPieceUI.SetActive(node.room.isDiscovered);
            }
        }
    }

    public void CloseNotebook()
    {
        notebookPanel.SetActive(false);
        actionMenuPanel.SetActive(true);
    }

    public void NextNotebookPage()
    {
        if (currentNotebookPageIndex < notebookPages.Length - 1)
        {
            currentNotebookPageIndex++;
            UpdateNotebookView();
        }
    }

    public void PreviousNotebookPage()
    {
        if (currentNotebookPageIndex > 0)
        {
            currentNotebookPageIndex--;
            UpdateNotebookView();
        }
    }

    private void UpdateNotebookView()
    {
        for (int i = 0; i < notebookPages.Length; i++)
        {
            if (notebookPages[i] != null)
                notebookPages[i].SetActive(i == currentNotebookPageIndex);
        }

        if (currentNotebookPageIndex == 2)
        {
            foreach (ClueNode clue in evidenceClues)
            {
                if (clue.clueUI != null)
                    clue.clueUI.SetActive(clue.hasFound);
            }
        }
    }


    public void DiscoverClue(string id)
    {
        for (int i = 0; i < evidenceClues.Count; i++)
        {
            if (evidenceClues[i].clueID == id)
            {
                ClueNode temp = evidenceClues[i];
                temp.hasFound = true;
                evidenceClues[i] = temp;
                break;
            }
        }
    }

    public void UnlockSuspect(string suspectID)
    {
        if (boardManager != null)
        {
            boardManager.MeetSuspect(suspectID);
        }
        else
        {
            Debug.LogError("MainGameManager is missing the MurderBoard link! Please drag Page2_MurderBoard into the Board Manager slot.");
        }
    }
}