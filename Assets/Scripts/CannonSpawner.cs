using UnityEngine;
using System.Collections;

public class CannonSpawner : MonoBehaviour
{
    public GameObject cannonballPrefab; // Assign the prefab in Inspector
    public Transform spawnPoint; // Assign the empty GameObject as the spawn location
    public float fireRate = 2f; // Base time between shots
    void Start()
    {
        bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 0) == 1;
        if (isEasyMode)
        {
            fireRate = fireRate*(5.0f/3.0f);
        }
        StartCoroutine(FireCannonballs());
    }

    IEnumerator FireCannonballs()
    {
        while (true)
        {
            SpawnCannonball();
            yield return new WaitForSeconds(fireRate);
        }
    }

    void SpawnCannonball()
    {

        Instantiate(cannonballPrefab, spawnPoint.position, spawnPoint.rotation);
    }
}

