using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePanels : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject completedPanel;
    [SerializeField] private TMPro.TextMeshProUGUI attemptText;
    [SerializeField] private GameObject defaultUI; // Reference to the default UI GameObject
    [SerializeField] private Material speedLinesMaterial; // Reference to the speed lines material
    private LevelManager LevelManager;

    public static bool isPaused = false;
    public bool isGameOver = false;
    private GameObject activePanel;
    private int nextSceneLoad;

    // Start is called before the first frame update
    void Start()
    {
        nextSceneLoad = SceneManager.GetActiveScene().buildIndex + 1;
        LevelManager = FindObjectOfType<LevelManager>();

        PlayerCollision.OnLevelComplete += CompletedLevel; //Subscribe to LevelCompleted
    }

    // Update is called once per frame
    void Update()
    {
        if(activePanel != gameOverPanel)
        {
            if (isGameOver)
            {
                GameOver();
            }
            if (activePanel != completedPanel)
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    if (pausePanel.activeSelf)
                    {
                        Resume();
                    }
                    else
                    {
                        Pause();
                    }
                }
            }
        }
        

    }

    public void GameOver()
    {
        activePanel = gameOverPanel;
        activePanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void Pause()
    {
        activePanel = pausePanel;
        showPanel();

        // Hide the default UI
        if (defaultUI != null)
        {
            defaultUI.SetActive(false);
        }
    }

    public void CompletedLevel()
    {
        //Get current levelAt
        int levelAt = PlayerPrefs.GetInt("levelAt");
        //If the current level is greater than the levelAt, set the levelAt to the current level
        if (levelAt < nextSceneLoad){
            PlayerPrefs.SetInt("levelAt", nextSceneLoad);
        }
        
        attemptText.text = "ATTEMPTS: " + LevelManager.GetAttempts().ToString();
        activePanel = completedPanel;
        LevelManager.OnLevelComplete();
        showPanel();

        // Hide the default UI
        if (defaultUI != null)
        {
            defaultUI.SetActive(false);
        }

        speedLinesMaterial.SetFloat("_SpeedLinesRemap", 1);
    }

    private void showPanel() 
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        activePanel.SetActive(true);
        Time.timeScale = 0f;
        isPaused = true;
    }

    public void Resume()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (activePanel != null)
        {
            activePanel.SetActive(false);
            activePanel = null;
        }

        Time.timeScale = 1f;
        isPaused = false;

        // Show the default UI when resuming
        if (defaultUI != null)
        {
            defaultUI.SetActive(true);
        }
    }

    public void Restart()
    {
        if (LevelManager != null)
        {
            Resume();
            LevelManager.RestartLevel();
        }
        else
        {
            Debug.LogError("LevelManager not found!");
        }
    }

    public void Levels() 
    {
        Resume();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Level Selections");
        
    }

    public void NextLevel() 
    {
        Resume(); // Ensure the game is resumed and the panel is closed
        GameManager.LoadScene(nextSceneLoad);
    }

    public void MainMenu()
    {
        Resume();
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("Main Menu");
    }

    private void OnDisable()
    {
        PlayerCollision.OnLevelComplete -= CompletedLevel;
    }

}
