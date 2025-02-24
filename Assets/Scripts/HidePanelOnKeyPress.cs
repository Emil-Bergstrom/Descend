using UnityEngine;

public class HidePanelOnKeyPress : MonoBehaviour
{
    public GameObject panel;

    void Start()
    {
        // Load the panel's state from PlayerPrefs (1 = visible, 0 = hidden)
        if (PlayerPrefs.HasKey("PanelState"))
        {
            bool isActive = PlayerPrefs.GetInt("PanelState") == 1;
            panel.SetActive(isActive);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(GamePanels.isPaused)
        {
            return;
        }

        if (Input.GetKeyDown(KeyCode.H))
        {
            // Toggle panel visibility
            bool newState = !panel.activeSelf;
            panel.SetActive(newState);

            // Save the state (1 = visible, 0 = hidden)
            PlayerPrefs.SetInt("PanelState", newState ? 1 : 0);
            PlayerPrefs.Save(); // Ensure the data is saved
        }
    }
}
