using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MoveToNextLevel : MonoBehaviour
{
    private int nextSceneLoad;

    // Start is called before the first frame update
    void Start()
    {
        nextSceneLoad = SceneManager.GetActiveScene().buildIndex + 1;
    }

    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Get current levelAt
            int levelAt = PlayerPrefs.GetInt("levelAt");
            //If the current level is greater than the levelAt, set the levelAt to the current level
            if (levelAt < nextSceneLoad){
                PlayerPrefs.SetInt("levelAt", nextSceneLoad);
            }
            SceneManager.LoadScene(nextSceneLoad);
        }
    }
}
