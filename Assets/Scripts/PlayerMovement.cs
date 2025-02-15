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
    bool isFalling = false;


    // Start is called before the first frame update
    void Start()
    {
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

        //Check if Player is falling
        if(rb.velocity.y < -0.1f){
            isFalling = true;
        }
        else
        {
            isFalling = false;
        }
        // Movement input
        if (Input.GetKey("w"))
        {
            rb.AddForce(forward * movementForce * Time.deltaTime);
            isMoving = true;
        }
        else if (Input.GetKey("s"))
        {
            rb.AddForce(-forward * movementForce * Time.deltaTime);
            isMoving = true;
        }
        else if (Input.GetKey("a"))
        {
            rb.AddForce(-right * movementForce * Time.deltaTime);
            isMoving = true;
        }
        else if (Input.GetKey("d"))
        {
            rb.AddForce(right * movementForce * Time.deltaTime);
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        animator.SetBool("IsRunning", isMoving);
        animator.SetBool("IsFalling", isFalling);


    }
}
