using UnityEngine;
using System.Collections;
using System;


public class PlayerCollision : MonoBehaviour
{
    public static event Action OnLevelComplete;


    public Rigidbody rb;
    [SerializeField] private LevelManager levelManager;

    public Collider runCollider;  // Reference to Running collider
    public Collider fallCollider;  // Reference to Falling collider
    public Animator animator;

    private bool isInStartArea = false;  // Flag to track if the character is in the start area
    private bool canEnterArea = true;    // Flag to control when the area can be entered again


    private void Start()
    {
        animator = GetComponent<Animator>();
        // Ensure only one collider is active at the start
        fallCollider.enabled = false;
        runCollider.enabled = true;
        animator.SetBool("IsFalling", false);
    }

    void FixedUpdate()
    {
        //Handles the collision of the falling states
        if (!isInStartArea)
        {
            if (Input.GetKey(KeyCode.Space))
            {
                runCollider.enabled = true; // enables the fastfalling collider that has the same shape as the runcollider
                fallCollider.enabled = false; 
            }
            else
            {
                runCollider.enabled = false; 
                fallCollider.enabled = true;
            }
        }

    }

    // Restart the game when the player collides with an obstacle
    void OnCollisionEnter(Collision collisionInfo)
    {

        if (collisionInfo.collider.tag == "Obstacle")
        {
            levelManager.RestartLevel();
        }
        else if (collisionInfo.collider.tag == "Finish")
        {
            OnLevelComplete?.Invoke();
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the character entered the StartAndEnd area
        if (other.CompareTag("StartAndEnd") && !isInStartArea && canEnterArea)
        {
            fallCollider.enabled = false;  
            runCollider.enabled = true;    
            Debug.Log("Entered Start Area");
            isInStartArea = true;          
            animator.SetBool("IsFalling", false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the character exits the StartAndEnd area
        if (other.CompareTag("StartAndEnd") && isInStartArea)
        {
            fallCollider.enabled = true;   // Re-enable fall collider
            runCollider.enabled = false;   // Disable run collider
            Debug.Log("Exited Start Area");
            animator.SetBool("IsFalling", true);
            isInStartArea = false;         // Set flag to false when the character exits

            StartCoroutine(DelayReentry());

        }
    }

    private IEnumerator DelayReentry()
    {
        canEnterArea = false; // Prevent re-entry
        yield return new WaitForSeconds(3.0f); // Delay (adjust as needed)
        canEnterArea = true;  // Allow re-entry again
    }

}


