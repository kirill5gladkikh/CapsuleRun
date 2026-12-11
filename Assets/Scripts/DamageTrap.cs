using UnityEngine;

public class DamageTrap : MonoBehaviour
{
    [SerializeField] private int damage = 20;

    // Unity calls this once when an object enters the red cube.
    private void OnTriggerEnter(Collider other)
    {
        // Look for the player script on the object that entered.
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            player.TakeDamage(damage);
        }
    }
}
