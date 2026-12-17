using UnityEngine;

public class DamageTrap : PlayerEffect
{
    [SerializeField] private int damage = 20;

    protected override bool Apply(PlayerController player)
    {
        player.TakeDamage(damage);
        return false; // The trap stays on the map.
    }
}
