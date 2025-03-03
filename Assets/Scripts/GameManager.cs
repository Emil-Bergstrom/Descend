using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
        Console.WriteLine("Scene changed to " + sceneName);
    }

    public static void LoadScene(int sceneNumber)
    {
        SceneManager.LoadScene(sceneNumber);
    }

    public static void ResetProgress()
    {
        Console.WriteLine("Reseting Progress...");
        PlayerPrefs.DeleteAll();
    }

    public static void QuitGame()
    {
        Console.WriteLine("Quiting game...");
        Application.Quit();
    }
}
