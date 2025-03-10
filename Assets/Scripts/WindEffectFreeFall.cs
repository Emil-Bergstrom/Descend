using UnityEngine;

public class WindEffectFreeFall : MonoBehaviour
{
    public AudioSource windSound;
    public float detectionRange = 5f;
    public float maxVolume = 1f;
    public float fadeSpeed = 2f; // Speed of volume change

    void Update()
    {
        bool obstacleNearby = false;

        // Check for obstacles in range using OverlapSphere (efficient)
        Collider[] obstacles = Physics.OverlapSphere(transform.position, detectionRange);
        foreach (Collider col in obstacles)
        {
            if (col.CompareTag("Obstacle"))
            {
                obstacleNearby = true;
                break;
            }
        }

        // Smooth volume transition
        if (obstacleNearby)
        {
            if (!windSound.isPlaying) windSound.Play(); // Play if not already
            windSound.volume = Mathf.Lerp(windSound.volume, maxVolume, Time.deltaTime * fadeSpeed);
        }
        else
        {
            windSound.volume = Mathf.Lerp(windSound.volume, 0f, Time.deltaTime * fadeSpeed);
            if (windSound.volume < 0.01f) windSound.Stop(); // Stop when almost silent
        }
    }
}