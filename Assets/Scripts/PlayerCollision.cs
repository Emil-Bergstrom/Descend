using UnityEngine;
using System.Collections;
using System;

public class PlayerCollision : MonoBehaviour
{
    public static event Action OnLevelComplete;

    public Rigidbody rb;
    [SerializeField] private GamePanels gamePanel;
    [SerializeField] private LevelManager levelManager;
    [SerializeField] private LevelTimer levelTimer; // Reference to the LevelTimer script
    [SerializeField] private ThirdPersonCamera camera;
    public bool isRagdoll = false;

    public Animator animator;

    private bool isInStartArea = false;  // Flag to track if the character is in the start area
    private bool canEnterArea = true;    // Flag to control when the area can be entered again
    private PlayerMovement playerMovement;
    

    private void Start()
    {
        animator = GetComponent<Animator>();
        animator.SetBool("IsFalling", false);

        SetRagdoll(false);
    }

    void SetRagdoll(bool active)
    {
        isRagdoll = active;
        animator.enabled = !active;
        Collider[] colliders = this.gameObject.GetComponentsInChildren<Collider>();
        
        

        foreach (Collider c in colliders)
        {
            c.isTrigger = !active;
            c.enabled = active;
        }

        this.gameObject.GetComponent<BoxCollider>().enabled = !active;
        this.gameObject.GetComponent<BoxCollider>().isTrigger = active;

    }

    // Restart the game when the player collides with an obstacle
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "Obstacle")
        {
            SetRagdoll(true);
            levelTimer.StopTimer();
            camera.isRagdoll = true;
            gamePanel.isGameOver = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the character entered the StartAndEnd area
        if (other.CompareTag("StartAndEnd") && !isInStartArea && canEnterArea)
        {
            Debug.Log("Entered Start Area");
            isInStartArea = true;
            animator.SetBool("IsFalling", false);
        }
        // Check if the character entered the Finish area
        if(other.CompareTag("Finish") && !(isRagdoll))
        {
            OnLevelComplete?.Invoke();
            levelTimer.StopTimerAndSaveBestTime();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the character exits the StartAndEnd area
        if (other.CompareTag("StartAndEnd") && isInStartArea)
        {
            Debug.Log("Exited Start Area");
            animator.SetBool("IsFalling", true);
            isInStartArea = false; // Set flag to false when the character exits

            levelTimer.StartTimer();
            StartCoroutine(DelayReentry());
        }
    }

    private IEnumerator DelayReentry()
    {
        canEnterArea = false; // Prevent re-entry
        yield return new WaitForSeconds(3.0f); // Delay (adjust as needed)
        canEnterArea = true; // Allow re-entry again
    }
}



