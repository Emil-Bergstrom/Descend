using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class ModelVisibility : MonoBehaviour
{
    private RectTransform buttonRect;
    private RectTransform viewportRect;
    private Transform modelParent;
    private bool isVisible = true;
    private bool initialized = false;

    void Start()
    {
        buttonRect = GetComponentInParent<Button>().GetComponent<RectTransform>();
        modelParent = transform.Find("ModelParent"); // Find the 3D model holder

        if (modelParent == null)
        {
            Debug.LogError("ModelParent not found! Make sure your model is inside an empty parent.");
        }

        ScrollRect scrollRect = GetComponentInParent<ScrollRect>();
        if (scrollRect != null)
        {
            viewportRect = scrollRect.viewport;
        }
        else
        {
            Debug.LogError("No ScrollRect found! Make sure this script is inside a level button.");
        }

        StartCoroutine(DelayedInit());
    }

    IEnumerator DelayedInit()
    {
        yield return new WaitForEndOfFrame(); // Wait for UI to update
        initialized = true;
    }

    void Update()
    {
        if (!initialized || viewportRect == null || buttonRect == null || modelParent == null) return;

        bool shouldBeVisible = IsButtonVisibleInViewport();

        if (shouldBeVisible && !isVisible)
        {
            modelParent.gameObject.SetActive(true); // Show the model when inside viewport
            isVisible = true;
        }
        else if (!shouldBeVisible && isVisible)
        {
            modelParent.gameObject.SetActive(false); // Hide the model when outside
            isVisible = false;
        }
    }

    bool IsButtonVisibleInViewport()
    {
        Rect buttonWorldRect = GetWorldRect(buttonRect);
        Rect viewportWorldRect = GetWorldRect(viewportRect);
        return buttonWorldRect.Overlaps(viewportWorldRect);
    }

    Rect GetWorldRect(RectTransform rectTransform)
    {
        Vector3[] corners = new Vector3[4];
        rectTransform.GetWorldCorners(corners);

        float x = corners[0].x;
        float y = corners[0].y;
        float width = corners[2].x - corners[0].x;
        float height = corners[2].y - corners[0].y;

        return new Rect(x, y, width, height);
    }
}
