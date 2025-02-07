using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttemptDisplay : MonoBehaviour
{
    // Drag and drop the Text UI component here
    [SerializeField] private TMPro.TextMeshProUGUI attemptText;
    [SerializeField] private AttemptCounter attemptCounter;

    void Start()
    {
        UpdateAttemptText();
    }



    public void UpdateAttemptText()
    {
        int attempts = attemptCounter.GetAttempts();
        attemptText.text =attempts.ToString();
    }
}
