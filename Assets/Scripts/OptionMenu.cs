using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.Audio;

public class OptionMenu : MonoBehaviour
{
    [SerializeField] private GameObject optionMenu;
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private Toggle easyModeToggle;

    [SerializeField] private TMP_Dropdown colorMode;

    [SerializeField] private ColorblindMode colorblindMode;

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundFXSlider;
    [SerializeField] private AudioMixer audioMixer;


    // Start is called before the first frame update
    void Start()
    {
        MainMenuPanel();
        colorMode.onValueChanged.AddListener(ColorModeChanged);
        easyModeToggle.onValueChanged.AddListener(EasyModeChanged);

        musicSlider.value = audioMixer.GetFloat("musicVolume", out float musicVolume) ? Mathf.Pow(10, musicVolume / 20) : 1;
        soundFXSlider.value = audioMixer.GetFloat("soundFXVolume", out float soundFXVolume) ? Mathf.Pow(10, soundFXVolume / 20) : 1;


        int easyModeIndex = PlayerPrefs.GetInt("EasyMode", 0);
        easyModeToggle.isOn = easyModeIndex == 1;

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

    void EasyModeChanged(bool isOn)
    {
        if (isOn)
        {
            Debug.Log("Easy Mode is On");
            PlayerPrefs.SetInt("EasyMode", 1);
        }
        else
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
