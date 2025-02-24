using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private AttemptCounter attemptCounter;

    void Update()
    {
        if (Input.GetKey("r"))
        {
            RestartLevel();
        }
    }

    public void RestartLevel()
    {
        Debug.Log("Restarting level...");
        attemptCounter.IncrementAttemptCounter();

        GameManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void OnLevelComplete()
    {
        int attempts = attemptCounter.GetAttempts();
        Debug.Log("Level complete! Attempts: " + attempts);
    }

    public int GetAttempts()
    {
        return attemptCounter.GetAttempts();
    }
}