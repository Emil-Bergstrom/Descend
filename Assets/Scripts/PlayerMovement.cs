using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Animator animator;
    public Transform cameraTransform; // Reference to the camera transform
    public float movementForce;
    private float allMaxFallSpeed;
    public float maxFallSpeed; // Set the terminal velocity (max falling speed)
    public float fastFallMultiplier; // Multiplier for fast fall speed
    public float fallAccelerationRate; // Rate for both acceleration and deceleration
    public float fastFallForce; // New variable for fast fall acceleration
    public float fastFallMovementMultiplier; // Variable for movement restriction during fast fall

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
        //maxFallSpeed = maxFallSpeed/2;
        currentMaxFallSpeed = maxFallSpeed;
        targetMaxFallSpeed = maxFallSpeed;

        allMaxFallSpeed = maxFallSpeed;
        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 1) == 1;
        SetEasyMode(isEasyMode);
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

        // Update movement multiplier based on fast falling state
        movementMultiplier = isFastFalling ? fastFallMovementMultiplier : 1f;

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



        // Handle fast falling
        if (Input.GetKey(KeyCode.Space))
        {
            isFastFalling = true;
            targetMaxFallSpeed = maxFallSpeed * fastFallMultiplier;
            // Add downward force when fast falling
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

        //Update animation parameters for the animation
        animator.SetInteger("MovingDirection", movingDirection);
        animator.SetBool("IsFastFalling", isInFastFallingAnimation);


        // Print current velocity
        Debug.Log($"Velocity: {rb.velocity}, Max Fall Speed: {currentMaxFallSpeed}");
    }

    public void SetEasyMode(bool isEasyMode)
    {
        maxFallSpeed = isEasyMode ? allMaxFallSpeed * (3f / 5f) : allMaxFallSpeed;
    }
}
