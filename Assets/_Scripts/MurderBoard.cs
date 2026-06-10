using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

[System.Serializable]
public class CharacterProfile
{
    public string characterID;
    public RectTransform pinButton;

    [Header("Visuals")]
    public Sprite knownMugshot;

    [Header("Dossier Info")]
    public string characterName;
    public string familyRole;
    [TextArea(3, 5)]
    public string knownDetails;

    [Header("Trigger")]
    public bool hasMet;
}

public class MurderBoard : MonoBehaviour
{
    [Header("UI Connections")]
    public GameObject stringPrefab;
    public Transform linesContainer;

    [Header("Polaroid Profile UI")]
    public Image faceImage;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI roleText;
    public TextMeshProUGUI cluesText;

    [Header("Character Data")]
    public List<CharacterProfile> characterProfiles;

    private RectTransform firstSelectedPin;
    private RectTransform secondSelectedPin;

    private void Start()
    {
        ShowDefaultLeftPage();
    }

    public void OnPinClicked(GameObject clickedPinObj)
    {
        RectTransform clickedPin = clickedPinObj.GetComponent<RectTransform>();

        UpdateProfileDisplay(clickedPin);

        if (firstSelectedPin == clickedPin)
        {
            SetPinSelection(firstSelectedPin, false);
            firstSelectedPin = null;
        }
        else if (secondSelectedPin == clickedPin)
        {
            SetPinSelection(secondSelectedPin, false);
            secondSelectedPin = null;
        }
        else if (firstSelectedPin == null)
        {
            firstSelectedPin = clickedPin;
            SetPinSelection(firstSelectedPin, true);
        }
        else if (secondSelectedPin == null)
        {
            secondSelectedPin = clickedPin;
            SetPinSelection(secondSelectedPin, true);
        }
        else
        {
            SetPinSelection(secondSelectedPin, false);
            secondSelectedPin = clickedPin;
            SetPinSelection(secondSelectedPin, true);
        }
    }

    private void SetPinSelection(RectTransform pin, bool isSelected)
    {
        if (pin == null) return;
        TextMeshProUGUI textComp = pin.GetComponentInChildren<TextMeshProUGUI>();
        if (textComp != null)
        {
            textComp.fontStyle = isSelected ? FontStyles.Bold : FontStyles.Normal;
            textComp.transform.localScale = isSelected ? new Vector3(1.15f, 1.15f, 1f) : Vector3.one;
        }
    }

    private void UpdateProfileDisplay(RectTransform clickedPin)
    {
        foreach (CharacterProfile profile in characterProfiles)
        {
            if (profile.pinButton == clickedPin)
            {
                nameText.text = profile.characterName;

                if (profile.hasMet)
                {
                    if (profile.knownMugshot != null)
                    {
                        faceImage.gameObject.SetActive(true);
                        faceImage.sprite = profile.knownMugshot;
                    }
                    else
                    {
                        faceImage.gameObject.SetActive(false);
                    }

                    roleText.text = profile.familyRole;
                    cluesText.text = profile.knownDetails;
                }
                else
                {
                    faceImage.gameObject.SetActive(false);
                    roleText.text = "???????????????";
                    cluesText.text = "??????????????????????????????";
                }
                return;
            }
        }
    }

    public void MeetSuspect(string id)
    {
        Debug.Log("ALARM: The button just sent the word [" + id + "] to the Murder Board.");

        bool foundMatch = false;
        for (int i = 0; i < characterProfiles.Count; i++)
        {
            if (characterProfiles[i].characterID.Trim().ToLower() == id.Trim().ToLower())
            {
                characterProfiles[i].hasMet = true;
                Debug.Log("SUCCESS: We found a match! " + characterProfiles[i].characterName + " is unlocked.");
                foundMatch = true;
                break;
            }
        }

        if (!foundMatch)
        {
            Debug.LogError("ERROR: The board has NO idea who [" + id + "] is! Check your Character Data list to make sure the ID matches exactly.");
        }
    }

    public void CreateConnection(Sprite connectionShape)
    {
        if (firstSelectedPin == null || secondSelectedPin == null) return;

        GameObject newString = Instantiate(stringPrefab, linesContainer);
        RectTransform stringUI = newString.GetComponent<RectTransform>();

        stringUI.SetParent(linesContainer, false);

        Vector3 localStart = linesContainer.InverseTransformPoint(firstSelectedPin.position);
        Vector3 localEnd = linesContainer.InverseTransformPoint(secondSelectedPin.position);
        Vector3 localDir = localEnd - localStart;

        stringUI.anchorMin = new Vector2(0.5f, 0.5f);
        stringUI.anchorMax = new Vector2(0.5f, 0.5f);
        stringUI.pivot = new Vector2(0.5f, 0.5f);

        stringUI.localPosition = localStart + (localDir / 2f);

        
        float angle = Mathf.Atan2(localDir.y, localDir.x) * Mathf.Rad2Deg;
        stringUI.localRotation = Quaternion.Euler(0, 0, angle);
        stringUI.sizeDelta = new Vector2(localDir.magnitude, stringUI.sizeDelta.y);

        newString.GetComponent<Image>().sprite = connectionShape;

        ResetSelection();
    }

    public void CancelConnection()
    {
        ResetSelection();
        ShowDefaultLeftPage();
    }

    private void ResetSelection()
    {
        SetPinSelection(firstSelectedPin, false);
        SetPinSelection(secondSelectedPin, false);
        firstSelectedPin = null;
        secondSelectedPin = null;
    }

    private void ShowDefaultLeftPage()
    {
        if (faceImage != null) faceImage.gameObject.SetActive(false);

        nameText.text = "???????????????";
        roleText.text = "???????????????";
        cluesText.text = "??????????????????????????????";
    }
}