using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnappyPlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Animator animator;
    public Transform cameraTransform; // Reference to the camera transform
    public float movementForce;
    public float maxFallSpeed; // Set the terminal velocity (max falling speed)
    public float fastFallMultiplier; // Multiplier for fast fall speed
    public float fallAccelerationRate; // Rate for both acceleration and deceleration
    public float fastFallForce; // New variable for fast fall acceleration

    private bool isFastFalling = false;
    private bool isInFastFallingAnimation = false;
    private float currentMaxFallSpeed;
    private float targetMaxFallSpeed;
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
        currentMaxFallSpeed = maxFallSpeed;
        targetMaxFallSpeed = maxFallSpeed;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Get the camera's forward and right directions
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Keep movement on the horizontal plane
        forward.y = 0;
        right.y = 0;
        forward.Normalize();
        right.Normalize();

        bool isIdle = true;
        Vector3 moveDirection = Vector3.zero; // Stores movement direction

        // Check input and set movement direction
        if (Input.GetKey("up") || Input.GetKey("w"))
        {
            moveDirection += forward;
            movingDirection = 1;
            isIdle = false;
        }
        if (Input.GetKey("down") || Input.GetKey("s"))
        {
            moveDirection -= forward;
            movingDirection = 4;
            isIdle = false;
        }
        if (Input.GetKey("left") || Input.GetKey("a"))
        {
            moveDirection -= right;
            movingDirection = 3;
            isIdle = false;
        }
        if (Input.GetKey("right") || Input.GetKey("d"))
        {
            moveDirection += right;
            movingDirection = 2;
            isIdle = false;
        }

        if (isIdle)
        {
            movingDirection = 0;
        }

        // Normalize to maintain consistent speed in diagonal movement
        if (moveDirection.magnitude > 0)
        {
            moveDirection.Normalize();
        }

        // Adjust movement multiplier for fast falling
        movementMultiplier = isFastFalling ? 0.2f : 1f;

        // Apply constant velocity movement (X and Z)
        Vector3 velocity = moveDirection * movementForce * movementMultiplier;

        // Preserve Y velocity (falling)
        velocity.y = rb.velocity.y;

        rb.velocity = velocity;

        // Handle fast falling
        if (Input.GetKey(KeyCode.Space))
        {
            isFastFalling = true;
            targetMaxFallSpeed = maxFallSpeed * fastFallMultiplier;
            rb.AddForce(Vector3.down * fastFallForce * Time.fixedDeltaTime);
            isInFastFallingAnimation = true;
        }
        else
        {
            isInFastFallingAnimation = false;
            targetMaxFallSpeed = maxFallSpeed;
            if (currentMaxFallSpeed <= maxFallSpeed)
            {
                isFastFalling = false;
            }
        }

        // Smoothly transition between normal and fast fall speeds
        currentMaxFallSpeed = Mathf.MoveTowards(currentMaxFallSpeed, targetMaxFallSpeed, fallAccelerationRate * Time.fixedDeltaTime);

        // Apply terminal velocity with current max fall speed
        if (rb.velocity.y < -currentMaxFallSpeed)
        {
            rb.velocity = new Vector3(rb.velocity.x, -currentMaxFallSpeed, rb.velocity.z);
        }

        // Update animation parameters
        animator.SetInteger("MovingDirection", movingDirection);
        animator.SetBool("IsFastFalling", isInFastFallingAnimation);
    }

}