using UnityEngine;

public class HealthPickup : PlayerEffect
{
    [SerializeField] private int healAmount = 25;

    protected override bool Apply(PlayerController player)
    {
        // The pickup disappears only when the player gains health.
        return player.TryHeal(healAmount);
    }
}
