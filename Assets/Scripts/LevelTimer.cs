using UnityEngine;
using TMPro;

public class LevelTimer : MonoBehaviour
{
    private float levelTimer = 0f; // Timer to track the elapsed time
    private bool isTiming = false; // Flag to check if the timer is running
    [SerializeField] private TextMeshProUGUI bestTimeText; // Reference to the UI Text element for best time
    [SerializeField] private TextMeshProUGUI currentTimeText; // Reference to the UI Text element for current time
    [SerializeField] private TextMeshProUGUI attemptTimeText; // Reference to the UI Text element for current attempt time

    private void Start()
    {
        UpdateBestTimeText(); // Update the text when the level starts
    }

    private void Update()
    {
        // Update the timer if it is running
        if (isTiming)
        {
            levelTimer += Time.deltaTime;
            UpdateCurrentTimeText(); // Update the current time text
        }
    }

    public void StartTimer()
    {
        levelTimer = 0f; // Reset the timer
        isTiming = true; // Start the timer
    }

    public void StopTimer()
    {
        isTiming = false;
    }

    public void StopTimerAndSaveBestTime()
    {
        isTiming = false; // Stop the timer

        // Get the current level index
        int currentLevelIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        // Get the personal best time for the current level
        float personalBestTime = PlayerPrefs.GetFloat("Level" + currentLevelIndex + "BestTime", float.MaxValue);

        // Check if the current time is better than the personal best time
        if (levelTimer < personalBestTime)
        {
            // Save the new personal best time
            PlayerPrefs.SetFloat("Level" + currentLevelIndex + "BestTime", levelTimer);
            Debug.Log("New personal best time: " + levelTimer);
        }

        UpdateBestTimeText(); // Update the text with the new best time
        UpdateAttemptTimeText(); // Update the text with the current attempt time
    }

    private void UpdateBestTimeText()
    {
        // Get the current level index
        int currentLevelIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;

        // Get the personal best time for the current level
        float personalBestTime = PlayerPrefs.GetFloat("Level" + currentLevelIndex + "BestTime", float.MaxValue);

        // Check if the personal best time is still the default value
        if (personalBestTime == float.MaxValue)
        {
            bestTimeText.text = "BEST: N/A";
        }
        else
        {
            // Update the UI Text element with the personal best time
            if (bestTimeText != null)
            {
                bestTimeText.text = "BEST: " + personalBestTime.ToString("F2") + "s";
            }
        }
    }

    private void UpdateCurrentTimeText()
    {
        // Update the UI Text element with the current timer value
        if (currentTimeText != null)
        {
            currentTimeText.text = levelTimer.ToString("F2") + "s";
        }
    }

    private void UpdateAttemptTimeText()
    {
        // Update the UI Text element with the current attempt time
        if (attemptTimeText != null)
        {
            attemptTimeText.text = "TIME: " + levelTimer.ToString("F2") + "s";
        }
    }
}



