using UnityEngine;
using System.Collections;

public class SidewayObstacle : MonoBehaviour
{
    public float speed = 5f; // Speed of the bird
    public Vector3 initialDirection = Vector3.forward; // Initial direction, set in the Inspector
    public float delay = 0.1f; // Delay before rotating the bird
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

        // Start the coroutine to delay the rotation
        StartCoroutine(DelayedRotation());
    }

    private IEnumerator DelayedRotation()
    {
        // Wait for half a second
        yield return new WaitForSeconds(delay);

        // Rotate 180 degrees around the axis of the direction
        if (Mathf.Abs(initialDirection.x) > 0)
        {
            transform.Rotate(180, 0, 0);
        }
        else if (Mathf.Abs(initialDirection.y) > 0)
        {
            transform.Rotate(0, 180, 0);
        }
        else if (Mathf.Abs(initialDirection.z) > 0)
        {
            transform.Rotate(0, 0, 180);
        }

        Debug.Log("Delayed rotation executed.");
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





