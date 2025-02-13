using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private AttemptCounter attemptCounter;
    private static Vector3 cameraSavedPosition = new Vector3(-22, 157, -7);
    private static Quaternion cameraSavedRotation = Quaternion.Euler(73.674f, -77.075f, 13.059f);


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
        Debug.Log(Quaternion.Euler(73.674f, -77.075f, 13.059f));
      
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

        Debug.Log("´SAVED NEW Camera Position: " + cameraSavedPosition);
        Debug.Log("SAVED NEW Camera Rotation: " + cameraSavedRotation);

        // Restore the camera's position and rotation
        Camera.main.transform.position = cameraSavedPosition;
        Camera.main.transform.rotation = cameraSavedRotation;

        Debug.Log("´New Camera Position: " + Camera.main.transform.position);
        Debug.Log("New Camera Rotation: " + Camera.main.transform.rotation);
    }
    public void OnLevelComplete()
    {
        int attempts = attemptCounter.GetAttempts();
        Debug.Log("Level complete! Attempts: " + attempts);
    }
}