using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LevelScrollReset : MonoBehaviour
{
    public ScrollRect scrollRect; // Assign in Inspector

    void Start()
    {
        StartCoroutine(ResetScrollPosition());
    }

    IEnumerator ResetScrollPosition()
    {
        yield return new WaitForEndOfFrame(); // Wait for UI to update
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 1f;
    }
}
