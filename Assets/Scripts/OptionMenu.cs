using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.UI;

public class OptionMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionMenu;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private TMP_Dropdown easyMode;
    [SerializeField] private TMP_Dropdown colorMode;

    [SerializeField] private ColorblindMode colorblindMode;

    // Start is called before the first frame update
    void Start()
    {
        MainMenuPanel();
        easyMode.onValueChanged.AddListener(EasyModeChanged);
        colorMode.onValueChanged.AddListener(ColorModeChanged);

        int easyModeIndex = PlayerPrefs.GetInt("EasyMode", 0);
        easyMode.value = easyModeIndex;

        int mode = PlayerPrefs.GetInt("ColorblindMode", 0);
        colorMode.value = mode;
        ColorModeChanged(mode);

    }

    void Update()
    {
        if (optionMenu.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                MainMenuPanel();
            }
        }
    }

    void EasyModeChanged(int index)
    {
        if (easyMode.options[index].text == "On")
        {
            Debug.Log("Easy Mode is On");
            PlayerPrefs.SetInt("EasyMode", 1);
        }
        else if (easyMode.options[index].text == "Off")
        {
            Debug.Log("Easy Mode is Off");
            PlayerPrefs.SetInt("EasyMode", 0);
        }
        PlayerPrefs.Save();
    }

    void ColorModeChanged(int index)
    {
        // Save selection
        PlayerPrefs.SetInt("ColorblindMode", index);
        PlayerPrefs.Save();
    }

    public void MainMenuPanel()
    { 
        optionMenu.SetActive(false);
        mainMenu.SetActive(true);
    }

    public void OptionPanel()
    {
        mainMenu.SetActive(false);
        optionMenu.SetActive(true);
    }



}
