using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public Rigidbody rb;
    [SerializeField] private LevelManager levelManager;

    // Restart the game when the player collides with an obstacle
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "Obstacle")
        {
            
            levelManager.RestartLevel();
        }

    }

}
