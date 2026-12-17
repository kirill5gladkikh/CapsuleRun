using UnityEngine;

public class PlayerEffect : MonoBehaviour
{
    // Find the player once. Both the trap and the pickup use this code.
    protected void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();
        if (player != null)
        {
            bool removeEffect = Apply(player);
            if (removeEffect)
            {
                gameObject.SetActive(false);
            }
        }
    }

    // Each child defines its own effect. True means the object disappears.
    protected virtual bool Apply(PlayerController player)
    {
        return false;
    }
}
