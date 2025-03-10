using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChildCollisionHandler : MonoBehaviour
{
    private PlayerCollision player;

    private void Start()
    {
        player = GetComponentInParent<PlayerCollision>(); // Assuming "Player" is your main player script
        if(player == null){
            Debug.Log("Player not found in: " + this.gameObject);
        }
        else{
            Debug.Log("Player found in: " + this.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Obstacle"))
        {
            player.OnObstacleCollision();
        }
    }
}
