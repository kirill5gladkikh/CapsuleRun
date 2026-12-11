using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField] private int healAmount = 25;

    // Unity calls this when an object enters the green sphere.
    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            // At full health, TryHeal returns false and the sphere stays here.
            bool used = player.TryHeal(healAmount);
            if (used)
            {
                gameObject.SetActive(false);
            }
        }
    }
}
