using UnityEngine;

public class DecreaseTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // Ensure the player has the "Player" tag
        {
            // Get the Rigidbody component from the parent GameObject
            Rigidbody playerRb = other.GetComponentInParent<Rigidbody>();
            if (playerRb != null)
            {
                // Reduce only if falling
                if (playerRb.velocity.y < 0)
                {
                    playerRb.velocity = new Vector3(playerRb.velocity.x, playerRb.velocity.y * 0.4f, playerRb.velocity.z);
                }

                // Disable trigger to ensure it only happens once per fall
                GetComponent<Collider>().enabled = false;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Re-enable the trigger for future use when the player exits
            GetComponent<Collider>().enabled = true;
        }
    }
}
