using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MedalHandler : MonoBehaviour
{
    private LevelTimer levelTimer;
    private bool hasNotRun;
    
    private int personalBestMedal;

    private int currentMedal;

    private int currentLevelIndex;


    private void Awake()
    {
        AssignLevelTimer(); // Ensure correct LevelTimer
    }

    private void AssignLevelTimer()
    {       
        levelTimer = FindObjectOfType<LevelTimer>(); // Find LevelTimer in the scene

        if (levelTimer == null)
        {
            Debug.LogError("LevelTimer not found in the scene! Make sure it exists.");
        }
    }
    void Start()
    {
        hasNotRun = true;
        currentLevelIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
    }

    void Update()
    {
        if(levelTimer.isFinished && hasNotRun)
        {
            hasNotRun = false;

            personalBestMedal = PlayerPrefs.GetInt("Level" + currentLevelIndex + "BestMedal", 0);
            currentMedal = levelTimer.currentMedal;

            if(currentMedal >= 1){

                GameObject bronzeImage = transform.Find("BronzeMedal")?.gameObject;
                bronzeImage.SetActive(true);

                if(currentMedal >= 2){

                    GameObject silverImage = transform.Find("SilverMedal")?.gameObject;
                    silverImage.SetActive(true);

                    if(currentMedal == 3){

                        GameObject goldImage = transform.Find("GoldMedal")?.gameObject;
                        goldImage.SetActive(true);

                    }
                }
            }

            if(personalBestMedal == 1){
                GameObject bronzeImage = transform.Find("BestMedalBronze")?.gameObject;
                bronzeImage.SetActive(true);
            }
            else if(personalBestMedal == 2){
                GameObject silverImage = transform.Find("BestMedalSilver")?.gameObject;
                silverImage.SetActive(true);
            }
            else if(personalBestMedal == 3){
                GameObject goldImage = transform.Find("BestMedalGold")?.gameObject;
                goldImage.SetActive(true);
            }


        }

    }
}
