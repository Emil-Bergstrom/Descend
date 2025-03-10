using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class LevelSelectionMenu : MonoBehaviour
{
    public Transform buttonContainer; // UI container for buttons
    public GameObject levelButtonPrefab; // Prefab with button, text, and model holder

    [System.Serializable]
    public class LevelData
    {
        public string levelName;
        public GameObject levelPreviewModel;
    }

    public List<LevelData> levels = new List<LevelData>();

    void Start()
    {
        PopulateLevelButtons();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.LoadScene("Main Menu");
        }

    }

    void PopulateLevelButtons()
    {
        int levelAt = PlayerPrefs.GetInt("levelAt", 2); // Default to level 2

        for (int i = 0; i < levels.Count; i++)
        {
            
            GameObject buttonInstance = Instantiate(levelButtonPrefab, buttonContainer);
            buttonInstance.transform.localScale = Vector3.one;

            Button levelButton = buttonInstance.GetComponent<Button>();
            TMP_Text levelText = buttonInstance.transform.Find("LevelText").GetComponent<TMP_Text>();

            // Set Level Name
            levelText.text = levels[i].levelName;

            //Get Medals done for that Level ○● 🥈🏅🥉
            int levelBuildIndex = i + 2;

            int bestMedal = PlayerPrefs.GetInt("Level" + levelBuildIndex + "BestMedal", 0);
            GameObject medals = levelButton.transform.Find("Medals")?.gameObject;
            GameObject bronzeImage = medals.transform.Find("BronzeMedal")?.gameObject;
            GameObject silverImage = medals.transform.Find("SilverMedal")?.gameObject;
            GameObject goldImage = medals.transform.Find("GoldMedal")?.gameObject;

           if(bestMedal >= 1){

                bronzeImage.SetActive(true);

                if(bestMedal >= 2){

                    silverImage.SetActive(true);

                    if(bestMedal == 3){

                        goldImage.SetActive(true);

                    }
                }
            }else{
                bronzeImage.SetActive(false);
                silverImage.SetActive(false);
                goldImage.SetActive(false);

            }
                      
            

            // Set 3D Model Preview
            Transform modelHolder = buttonInstance.transform.Find("ModelHolder");
            Transform modelParent = modelHolder.transform.Find("ModelParent");

            //Set Medals



            if (modelParent != null && levels[i].levelPreviewModel != null)
            {
                GameObject preview = Instantiate(levels[i].levelPreviewModel, modelParent);
                preview.transform.localPosition = Vector3.zero;
                preview.transform.localScale = Vector3.one * 1.0f; // Adjust as needed

                // Store the original scale in a dictionary
                originalScales[preview] = preview.transform.localScale;

                // Add EventTrigger for hover effects
                AddEventTrigger(levelButton, preview);
            }

            // Lock levels that aren't unlocked yet
            if (i + 2 > levelAt)
                levelButton.interactable = false;

            int levelIndex = i + 2; // Calculate scene index
            levelButton.onClick.AddListener(() => GameManager.LoadScene(levelIndex));
        }
    }

    private Dictionary<GameObject, Vector3> originalScales = new Dictionary<GameObject, Vector3>();

    void AddEventTrigger(Button button, GameObject preview)
    {
        EventTrigger trigger = button.gameObject.AddComponent<EventTrigger>();

        EventTrigger.Entry pointerEnterEntry = new EventTrigger.Entry();
        pointerEnterEntry.eventID = EventTriggerType.PointerEnter;
        pointerEnterEntry.callback.AddListener((eventData) => { OnHoverEnter(button, preview); });
        trigger.triggers.Add(pointerEnterEntry);

        EventTrigger.Entry pointerExitEntry = new EventTrigger.Entry();
        pointerExitEntry.eventID = EventTriggerType.PointerExit;
        pointerExitEntry.callback.AddListener((eventData) => { OnHoverExit(button, preview); });
        trigger.triggers.Add(pointerExitEntry);
    }

    void OnHoverEnter(Button button, GameObject preview)
    {
        if (button.interactable)
        {
            Vector3 originalScale = originalScales[preview];
            LeanTween.scale(preview, originalScale * 1.2f, 0.2f).setEase(LeanTweenType.easeOutQuad); // Scale up by 20% over 0.2 seconds
        }
    }

    void OnHoverExit(Button button, GameObject preview)
    {
        if (button.interactable)
        {
            Vector3 originalScale = originalScales[preview];
            LeanTween.scale(preview, originalScale, 0.2f).setEase(LeanTweenType.easeOutQuad); // Scale back to original size over 0.2 seconds
        }
    }
}



