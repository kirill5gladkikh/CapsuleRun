// This class holds one player's health.
public class CharacterStats
{
    private int health;
    private int maxHealth;

    // Start with full health. The player needs at least 1 HP to play.
    public CharacterStats(int startingHealth)
    {
        if (startingHealth < 1)
        {
            startingHealth = 1;
        }
        maxHealth = startingHealth;
        Health = startingHealth;
    }

    public int MaxHealth
    {
        get { return maxHealth; }
    }

    public int Health
    {
        get { return health; }
        set
        {
            // value is the new HP. For example, 10 HP minus 20 damage gives -10.
            if (value < 0)
            {
                health = 0;
            }
            else if (value > maxHealth)
            {
                health = maxHealth;
            }
            else
            {
                health = value;
            }
        }
    }

    // Like exercise B7: 1 HP means alive, 0 HP means dead.
    public bool IsAlive
    {
        get { return health > 0; }
    }
}
