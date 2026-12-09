using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    [SerializeField, Min(1)] private int healAmount = 25;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null && player.TryHeal(healAmount))
            gameObject.SetActive(false);
    }
}
