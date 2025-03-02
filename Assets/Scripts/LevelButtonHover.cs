using UnityEngine;
using UnityEngine.EventSystems;

public class LevelButtonHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject levelPreviewModel; // Assign the 3D model for this button

    private Vector3 originalScale;

    void Start()
    {
        if (levelPreviewModel)
        {
            originalScale = levelPreviewModel.transform.localScale;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (levelPreviewModel)
        {
            // Scale up smoothly
            LeanTween.scale(levelPreviewModel, originalScale * 1.2f, 0.2f);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (levelPreviewModel)
        {
            // Scale back to normal
            LeanTween.scale(levelPreviewModel, originalScale, 0.2f);
        }
    }
}
