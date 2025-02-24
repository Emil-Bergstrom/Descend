using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfinityPlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Animator animator;
    public Transform cameraTransform; // Reference to the camera transform
    public float movementForce;

    private float movementMultiplier = 1f;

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

        bool isIdle = true; //check if no movement button is pressed

        forward.Normalize();
        right.Normalize();

        // Movement input with multiplier
        if (Input.GetKey("up") || Input.GetKey("w"))
        {
            rb.AddForce(forward * movementForce * movementMultiplier * Time.deltaTime);
            movingDirection = 1;
            isIdle = false;

        }
        if (Input.GetKey("down") || Input.GetKey("s"))
        {
            rb.AddForce(-forward * movementForce * movementMultiplier * Time.deltaTime);
            movingDirection = 4;
            isIdle = false;
        }
        if (Input.GetKey("left") || Input.GetKey("a"))
        {
            rb.AddForce(-right * movementForce * movementMultiplier * Time.deltaTime);
            movingDirection = 3;
            isIdle = false;
        }
        if (Input.GetKey("right") || Input.GetKey("d"))
        {
            rb.AddForce(right * movementForce * movementMultiplier * Time.deltaTime);
            movingDirection = 2;
            isIdle = false;
        }

        if (isIdle)
        {
            movingDirection = 0;
        }

        //Update animation parameters for the animation
        animator.SetInteger("MovingDirection", movingDirection);

    }

    // Method to decrease the current falling speed by 40%
    public void DecreaseFallingSpeed()
    {
        if (rb.velocity.y < 0)
        {
            rb.velocity = new Vector3(rb.velocity.x, rb.velocity.y * 0.6f, rb.velocity.z);
        }
        Debug.Log("SPEED DECREASED!");
    }
}
