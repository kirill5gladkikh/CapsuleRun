using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    // SerializeField lets us set these private fields in the Unity Inspector.
    [SerializeField] private int startingHealth = 100;
    [SerializeField] private float moveSpeed = 5f;
    private CharacterStats stats;
    private Rigidbody body;
    private bool finished;

    private void Start()
    {
        // Unity calls Start when the game begins. Give the player a body reference and its own stats.
        stats = new CharacterStats(startingHealth);
        body = GetComponent<Rigidbody>();
        finished = false;
    }

    private void Update()
    {
        // Press R once to load the arena again. This also brings back the pickups.
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene("Arena");
        }
    }

    private void FixedUpdate()
    {
        // Unity calls FixedUpdate at each physics step.
        if (stats.IsAlive && !finished)
        {
            MovePlayer();
        }
    }

    private void MovePlayer()
    {
        // A and D move left and right. S and W move back and forward.
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(x, 0, z);
        direction.Normalize(); // Keep the same speed when two keys are held.

        // Speed is distance per second. Multiply it by the time for one step.
        float distance = moveSpeed * Time.fixedDeltaTime;
        Vector3 next = body.position + direction * distance;
        next.x = KeepInRange(next.x, -8.5f, 8.5f);
        next.z = KeepInRange(next.z, -5.5f, 5.5f);
        body.MovePosition(next);
    }

    // Like exercise B5: stop at the edge if the next position is outside the arena.
    private float KeepInRange(float value, float min, float max)
    {
        if (value < min) return min;
        if (value > max) return max;
        return value;
    }

    public void TakeDamage(int damage)
    {
        // The trap sends the damage. The Health setter keeps HP at or above zero.
        if (!finished && damage > 0)
        {
            stats.Health -= damage;
        }
    }

    public bool TryHeal(int amount)
    {
        // The sphere uses this answer to decide whether to disappear.
        if (finished || !stats.IsAlive || stats.Health == stats.MaxHealth || amount <= 0)
        {
            return false;
        }

        // At 80 out of 100 HP, there is room for only 20 more.
        int missing = stats.MaxHealth - stats.Health;
        if (amount > missing)
        {
            amount = missing;
        }
        stats.Health += amount;
        return true;
    }

    public void ReachFinish()
    {
        // Only a living player can win.
        if (stats.IsAlive)
        {
            finished = true;
        }
    }

    private void OnGUI()
    {
        // Unity draws the labels here. Wait until Start has created the stats.
        if (stats == null) return;

        ShowText("Health: " + stats.Health + " / " + stats.MaxHealth, 10, 32, Color.green);
        ShowText("R — Restart", Screen.height - 60, 32, Color.red);
        if (finished)
        {
            ShowText("You win", Screen.height / 2 - 36, 48, Color.white);
        }
    }

    // Like ShowHp in class: pass in the text and display it on the game screen.
    private void ShowText(string text, int top, int size, Color color)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.alignment = TextAnchor.MiddleCenter;
        style.fontSize = size;
        style.normal.textColor = color;
        // Rect sets the left edge, top edge, width and height of the label.
        Rect area = new Rect(0, top, Screen.width, size + 24);
        GUI.Label(area, text, style);
    }
}
