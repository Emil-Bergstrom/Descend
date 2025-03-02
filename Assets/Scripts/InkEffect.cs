using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class InkEffect : MonoBehaviour
{
    public Image inkImagePrefab; // Assign an ink splat image prefab
    public Transform canvas; // Assign the UI Canvas

    public void DisplayInk()
    {
        if (inkImagePrefab != null && canvas != null)
        {
            for (int i = 0; i < 3; i++) // Spawn 3 ink splats
            {
                Image inkImage = Instantiate(inkImagePrefab, canvas);
                inkImage.gameObject.SetActive(true); // Ensure it is visible

                // Random position within Canvas bounds
                RectTransform canvasRect = canvas.GetComponent<RectTransform>();
                float x = Random.Range(-canvasRect.rect.width / 2, canvasRect.rect.width / 2);
                float y = Random.Range(-canvasRect.rect.height / 2, canvasRect.rect.height / 2);
                inkImage.rectTransform.anchoredPosition = new Vector2(x, y);

                // Random scale (small to large splats)
                float randomScale = Random.Range(10.0f, 15.0f); // Scale between 50% and 150%
                inkImage.rectTransform.localScale = new Vector3(randomScale, randomScale, 1);

                // Move behind all UI elements
                inkImage.transform.SetAsFirstSibling();

                // Start fade-out effect
                StartCoroutine(FadeOutAndDestroy(inkImage, 8f)); // Fades over 8 seconds
            }
        }
    }


    // Coroutine to fade out ink before destroying it
    private IEnumerator FadeOutAndDestroy(Image inkImage, float totalDuration)
    {
        Color originalColor = inkImage.color;
        float fadeDuration = 2f; // Duration of the fade-out
        float displayDuration = totalDuration - fadeDuration; // Time before starting the fade-out

        // Wait for the display duration
        yield return new WaitForSeconds(displayDuration);

        // Fade out over the fade duration
        float elapsedTime = 0f;
        while (elapsedTime < fadeDuration)
        {
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeDuration);
            inkImage.color = new Color(originalColor.r, originalColor.g, originalColor.b, alpha);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        Destroy(inkImage.gameObject); // Destroy after fading out
    }
}
