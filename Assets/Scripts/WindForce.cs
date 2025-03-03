using UnityEngine;

public class WindForce : MonoBehaviour
{
    public float windStrength = 10f;  // Adjust force
    private WindZone windZone;  // Reference to the Wind Zone component

    private void Start()
    {
        // Get the Wind Zone component attached to the same GameObject
        windZone = GetComponent<WindZone>();
        if (windZone == null)
        {
            Debug.LogError("WindZone component not found on the GameObject.");
        }
    }

    private float allMaxWindStrength;

    private void Start()
    {
        allMaxWindStrength = windStrength;

        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 1) == 1;
        SetEasyMode(isEasyMode);
    }

    private void OnTriggerStay(Collider other)
    {
        if (windZone == null) return;

        Rigidbody rb = other.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            // Apply force in the direction of the Wind Zone
            Vector3 windDirection = transform.forward;  // Wind Zone's forward direction
            rb.AddForce(windDirection.normalized * (windStrength * 0.15f), ForceMode.Acceleration);
        }
    }

    void SetEasyMode(bool isEasyMode)
    {
        windStrength = isEasyMode ? allMaxWindStrength * (1f / 2f) : allMaxWindStrength;
    }
}


