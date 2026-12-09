public class CharacterStats
{
    private int health;
    private readonly int maxHealth;

    public int MaxHealth => maxHealth;
    public bool IsAlive => Health > 0;

    public int Health
    {
        get => health;
        private set
        {
            if (value < 0)
                health = 0;
            else if (value > maxHealth)
                health = maxHealth;
            else
                health = value;
        }
    }

    public CharacterStats(int maximum)
    {
        maxHealth = System.Math.Max(1, maximum);
        Health = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (amount > 0)
            Health -= amount;
    }

    public void Heal(int amount)
    {
        if (amount > 0)
            Health += System.Math.Min(amount, MaxHealth - Health);
    }
}
