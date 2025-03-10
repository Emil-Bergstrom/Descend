using UnityEngine;

public class FinishLine : MonoBehaviour
{
    public AudioSource finishSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the player has the "Player" tag
        {
            finishSound.Play();
            Debug.Log("Finish line crossed!");
        }
    }
}
