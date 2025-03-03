using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public Animator animator;
    public Transform cameraTransform;
    public Material speedLinesMaterial; // Reference to the speed lines material
    public float movementForce;
    public float maxFallSpeed;
    public float fastFallMultiplier;
    public float fallAccelerationRate;
    public float fastFallForce;
    public float fastFallMovementMultiplier;

    private float currentMaxFallSpeed;
    private float targetMaxFallSpeed;
    private float movementMultiplier = 1f;

    int movingDirection;

    void Start()
    {
        movingDirection = 0;
        animator = GetComponent<Animator>();

        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }

        currentMaxFallSpeed = maxFallSpeed;
        targetMaxFallSpeed = maxFallSpeed;
    }

    void FixedUpdate()
    {
        // Calculate movement based on camera direction
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        bool isIdle = true;

        forward.Normalize();
        right.Normalize();

        movementMultiplier = (Input.GetKey(KeyCode.Space)) ? fastFallMovementMultiplier : 1f;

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

        // Fast falling mechanics
        if (Input.GetKey(KeyCode.Space))
        {
            targetMaxFallSpeed = maxFallSpeed * fastFallMultiplier;
            rb.AddForce(Vector3.down * fastFallForce * Time.fixedDeltaTime);
        }
        else
        {
            targetMaxFallSpeed = maxFallSpeed;
        }

        currentMaxFallSpeed = Mathf.MoveTowards(currentMaxFallSpeed, targetMaxFallSpeed, fallAccelerationRate * Time.fixedDeltaTime);

        // Clamp fall speed
        if (rb.velocity.y < -currentMaxFallSpeed)
        {
            rb.velocity = new Vector3(rb.velocity.x, -currentMaxFallSpeed, rb.velocity.z);
        }

        // Update animation
        animator.SetInteger("MovingDirection", movingDirection);
        animator.SetBool("IsFastFalling", Input.GetKey(KeyCode.Space));

        // **Dynamically adjust Speed Lines Remap based on velocity**
        if (speedLinesMaterial != null)
        {
            float fallSpeed = Mathf.Abs(rb.velocity.y); // Get absolute fall speed
            float remapValue = Mathf.Lerp(1.0f, 0.75f, fallSpeed / (maxFallSpeed * fastFallMultiplier));
            speedLinesMaterial.SetFloat("_SpeedLinesRemap", remapValue);
        }
    }
}
