using UnityEngine;

public class BirdController : MonoBehaviour
{
    public float speed = 5f; // Speed of the bird
    public Vector3 initialDirection = Vector3.forward; // Initial direction, set in the Inspector
    private Vector3 direction;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component not found on the bird prefab.");
            return;
        }

        // Set Rigidbody constraints based on the initial direction
        SetRigidbodyConstraints();

        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 0) == 1;
        if (isEasyMode)
        {
            speed = speed * (3.0f / 5.0f);
        }

        // Set the initial direction
        direction = initialDirection.normalized;
    }

    void FixedUpdate()
    {
        // Move the bird in the current direction
        rb.velocity = direction * speed;
    }

    void OnCollisionEnter(Collision collision)
    {
        // Reverse the direction upon collision
        direction = -direction;
        Debug.Log("Collision detected with " + collision.gameObject.name + ", reversing direction.");
    }

    private void SetRigidbodyConstraints()
    {
        // Freeze rotation
        rb.constraints = RigidbodyConstraints.FreezeRotation;

        // Constrain movement based on the initial direction
        if (Mathf.Abs(initialDirection.x) > 0)
        {
            rb.constraints |= RigidbodyConstraints.FreezePositionY | RigidbodyConstraints.FreezePositionZ;
        }
        else if (Mathf.Abs(initialDirection.y) > 0)
        {
            rb.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionZ;
        }
        else if (Mathf.Abs(initialDirection.z) > 0)
        {
            rb.constraints |= RigidbodyConstraints.FreezePositionX | RigidbodyConstraints.FreezePositionY;
        }
    }
}




