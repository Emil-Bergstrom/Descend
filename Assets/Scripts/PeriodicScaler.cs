using UnityEngine;
using System.Collections;

public class PeriodicScaler : MonoBehaviour
{
    public GameObject targetPrefab; // Assign the prefab in Inspector
    public float scaleFactor = 1.2f; // Factor by which to scale the prefab
    public float duration = 1f; // Duration for one complete shrink-grow cycle

    private Vector3 originalScale;

    void Start()
    {
        if (targetPrefab != null)
        {
            originalScale = targetPrefab.transform.localScale;
            bool isEasyMode = PlayerPrefs.GetInt("EasyMode", 0) == 1;
            if (isEasyMode)
            {
                duration = duration * (5.0f / 3.0f);
            }
            StartCoroutine(ScaleRoutine());
        }
        else
        {
            Debug.LogError("Target prefab is not assigned.");
        }
    }

    IEnumerator ScaleRoutine()
    {
        while (true)
        {
            // Grow
            yield return ScaleOverTime(originalScale * scaleFactor, duration / 2);
            // Shrink
            yield return ScaleOverTime(originalScale, duration / 2);
        }
    }

    IEnumerator ScaleOverTime(Vector3 targetScale, float duration)
    {
        Vector3 initialScale = targetPrefab.transform.localScale;
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            targetPrefab.transform.localScale = Vector3.Lerp(initialScale, targetScale, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        targetPrefab.transform.localScale = targetScale;
    }
}




