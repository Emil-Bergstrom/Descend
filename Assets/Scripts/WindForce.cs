using UnityEngine;

public class WindForce : MonoBehaviour
{
    public float windStrength = 10f;  // Adjust force
    public Vector3 windDirection = Vector3.forward;  // Change direction as needed

    private float allMaxWindStrength;

    private void Start()
    {
        allMaxWindStrength = windStrength;

        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 1) == 1;
        SetEasyMode(isEasyMode);
    }

    private void OnTriggerStay(Collider other)
    {
        Rigidbody rb = other.GetComponentInParent<Rigidbody>();
        if (rb != null)
        {
            //Temporary fix to decrease the force of the wind
            rb.AddForce(windDirection.normalized * (windStrength*0.15f), ForceMode.Acceleration);
        }
    }

    void SetEasyMode(bool isEasyMode)
    {
        windStrength = isEasyMode ? allMaxWindStrength * (1f / 2f) : allMaxWindStrength;
    }
}
