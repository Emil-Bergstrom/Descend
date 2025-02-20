using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GamePanels : MonoBehaviour
{
    [SerializeField] GameObject pausePanel;
    [SerializeField] GameObject completedPanel;
    private LevelManager LevelManager;

    public static bool isPaused = false;
    private GameObject activePanel;

    // Start is called before the first frame update
    void Start()
    {
        LevelManager = FindObjectOfType<LevelManager>();

        PlayerCollision.OnLevelComplete += CompletedLevel; //Subscribe to LevelCompleted
    }

    // Update is called once per frame
    void Update()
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

    public void Pause()
    {
        activePanel = pausePanel;
        showPanel();
    }

    public void CompletedLevel()
    {
        activePanel = completedPanel;
        LevelManager.OnLevelComplete();
        showPanel();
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
        int nextSceneLoad = SceneManager.GetActiveScene().buildIndex + 1;

        PlayerPrefs.SetInt("levelAt", nextSceneLoad);
        SceneManager.LoadScene(nextSceneLoad);
    }

    private void OnDisable()
    {
        PlayerCollision.OnLevelComplete -= CompletedLevel;
    }

}
