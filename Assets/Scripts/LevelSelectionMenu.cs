using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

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

            // Set 3D Model Preview
            Transform modelHolder = buttonInstance.transform.Find("ModelHolder");
            Transform modelParent = modelHolder.transform.Find("ModelParent");

            if (modelParent != null && levels[i].levelPreviewModel != null)
            {

                GameObject preview = Instantiate(levels[i].levelPreviewModel, modelParent);
                preview.transform.localPosition = Vector3.zero;
                preview.transform.localScale = Vector3.one * 1.0f; // Adjust as needed
            }

            // Lock levels that aren't unlocked yet
            if (i + 2 > levelAt)
                levelButton.interactable = false;

            int levelIndex = i + 2; // Calculate scene index
            levelButton.onClick.AddListener(() => GameManager.LoadScene(levelIndex));
        }
    }
}
