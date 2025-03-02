using UnityEngine;

public class InkTrigger : MonoBehaviour
{

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Apply ink effect to player UI
            InkEffect inkEffect = FindObjectOfType<InkEffect>();
            if (inkEffect != null)
            {
                inkEffect.DisplayInk();
            }

        }
    }
}
