using UnityEngine;

public class DamageTrap : MonoBehaviour
{
    [SerializeField, Min(1)] private int damage = 20;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
            player.TakeDamage(damage);
    }
}
