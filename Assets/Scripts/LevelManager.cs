using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private AttemptCounter attemptCounter;
    //private static Vector3 cameraSavedPosition = new Vector3(-28.52f, 378.86f, -7.01f);
    //private static Quaternion cameraSavedRotation = Quaternion.Euler(93.58f, -89.3f, 180f);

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
        //Debug.Log(Quaternion.Euler(93.58f, -89.3f, 180f));

        GameManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        

        //Debug.Log("´SAVED NEW Camera Position: " + cameraSavedPosition);
        //Debug.Log("SAVED NEW Camera Rotation: " + cameraSavedRotation);

        // Restore the camera's position and rotation
        //Camera.main.transform.position = cameraSavedPosition;
        //Camera.main.transform.rotation = cameraSavedRotation;

        //Debug.Log("´New Camera Position: " + Camera.main.transform.position);
        //Debug.Log("New Camera Rotation: " + Camera.main.transform.rotation);
    }
    public void OnLevelComplete()
    {
        int attempts = attemptCounter.GetAttempts();
        Debug.Log("Level complete! Attempts: " + attempts);
    }
}