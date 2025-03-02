using UnityEngine;
using System.Collections;

public class CannonSpawner : MonoBehaviour
{
    public GameObject cannonballPrefab; // Assign the prefab in Inspector
    public Transform spawnPoint; // Assign the empty GameObject as the spawn location
    public float fireRate = 2f; // Base time between shots
    public float fireRateVariation = 0.5f; // Variation in time between shots

    void Start()
    {
        StartCoroutine(FireCannonballs());
    }

    IEnumerator FireCannonballs()
    {
        while (true)
        {
            SpawnCannonball();
            float randomFireRate = fireRate + Random.Range(-fireRateVariation, fireRateVariation);
            yield return new WaitForSeconds(randomFireRate);
        }
    }

    void SpawnCannonball()
    {
        Instantiate(cannonballPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}

