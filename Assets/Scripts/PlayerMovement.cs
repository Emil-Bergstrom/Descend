using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Animator animator;
    public Rigidbody rb;
    public Transform cameraTransform; // Reference to the camera transform
    public float movementForce = 1000f;
    bool isMoving = false;
    int movingDirection; // Direction that character is moving(0 = standing still 1 = forward, 2 = right, 3 = left, 4 = backwards)

    // Start is called before the first frame update
    void Start()
    {
        movingDirection = 0;
        animator = GetComponent<Animator>();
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
            movingDirection = 1;
        }
        else if (Input.GetKey("s"))
        {
            rb.AddForce(-forward * movementForce * Time.deltaTime);
            movingDirection = 4;
        }
        else if (Input.GetKey("a"))
        {
            rb.AddForce(-right * movementForce * Time.deltaTime);
            movingDirection = 3;
        }
        else if (Input.GetKey("d"))
        {
            rb.AddForce(right * movementForce * Time.deltaTime);
            movingDirection = 2;
        }
        else
        {
            movingDirection = 0;
        }
        animator.SetInteger("MovingDirection", movingDirection);
    }
}
