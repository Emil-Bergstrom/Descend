using UnityEngine;
using UnityEngine.UI;

public class AttemptCounter : MonoBehaviour
{
    private string levelKey;
    [SerializeField] private TMPro.TextMeshProUGUI attemptDisplay; // Reference to the UI Text element

    void Start()
    {
        // Generate a unique key for the current level
        levelKey = "Attempts_" + UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;

        // Initialize the counter if it doesn't exist
        if (!PlayerPrefs.HasKey(levelKey))
        {
            PlayerPrefs.SetInt(levelKey, 0);
        }

        // Update the display with the current attempt count
        UpdateAttemptDisplay();
    }

    // Call this method when the level restarts
    public void IncrementAttemptCounter()
    {
        int currentAttempts = PlayerPrefs.GetInt(levelKey, 0); // Get current attempts
        currentAttempts++; // Increment the counter
        PlayerPrefs.SetInt(levelKey, currentAttempts); // Save it back to PlayerPrefs
        PlayerPrefs.Save(); // Ensure the data is saved

        // Update the display with the new attempt count
        UpdateAttemptDisplay();
    }

    // Call this method to get the current attempt count for the level
    public int GetAttempts()
    {
        return PlayerPrefs.GetInt(levelKey, 0);
    }

    // Update the UI Text element with the current attempt count
    private void UpdateAttemptDisplay()
    {
        if (attemptDisplay != null)
        {
            attemptDisplay.text = GetAttempts().ToString();
        }
    }
}