using UnityEngine;

public class Cannonball : MonoBehaviour
{
    public float speed = 15f;
    public float lifetime = 5f; // Destroy after 5 seconds

    void Start()
    {
        // Apply force forward
        GetComponent<Rigidbody>().velocity = transform.forward * speed;

        // Destroy the cannonball after a certain time
        Destroy(gameObject, lifetime);
    }

    //Destroy the cannonball when it hits something
    void OnCollisionEnter(Collision collision)
    {
        Destroy(gameObject);
    }
}
