using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SoundMixerManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;

    void Start()
    {
        // Load saved setting (if available)
        audioMixer.SetFloat("musicVolume", Mathf.Log10(PlayerPrefs.GetFloat("MusicVolume", 1f)) * 20);
        audioMixer.SetFloat("soundFXVolume", Mathf.Log10(PlayerPrefs.GetFloat("SoundFXVolume", 1f)) * 20);
    }
 
}
