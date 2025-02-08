using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Transform cameraTransform; // Reference to the camera transform
    public float movementForce = 1000f;
    public float maxFallSpeed = 60f; // Set the terminal velocity (max falling speed)

    // Start is called before the first frame update
    void Start()
    {
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform; // Automatically assign the main camera if not set
        }
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Get the camera's forward and right directions
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Remove the vertical component to keep movement on the horizontal plane
        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // Movement input
        if (Input.GetKey("w"))
        {
            rb.AddForce(forward * movementForce * Time.deltaTime);
        }
        if (Input.GetKey("s"))
        {
            rb.AddForce(-forward * movementForce * Time.deltaTime);
        }
        if (Input.GetKey("a"))
        {
            rb.AddForce(-right * movementForce * Time.deltaTime);
        }
        if (Input.GetKey("d"))
        {
            rb.AddForce(right * movementForce * Time.deltaTime);
        }

        // Clamp the falling speed to simulate terminal velocity
        
        if (rb.velocity.y < -maxFallSpeed)
        {
            rb.velocity = new Vector3(rb.velocity.x, -maxFallSpeed, rb.velocity.z);
        }
        

        // Print current velocity
        Debug.Log(rb.velocity);
    }
}
