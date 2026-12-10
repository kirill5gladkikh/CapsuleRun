using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    [SerializeField, Min(1)] private int startingHealth = 100;
    [SerializeField, Min(0)] private float moveSpeed = 5f;
    [SerializeField] private Vector2 movementLimits = new Vector2(8.5f, 5.5f);

    private Rigidbody body;
    private CharacterStats stats;
    private Vector2 direction;
    private bool finished;

    private void Start()
    {
        body = GetComponent<Rigidbody>();
        stats = new CharacterStats(startingHealth);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        direction = Vector2.zero;
        if (Input.GetKey(KeyCode.W)) direction.y += 1;
        if (Input.GetKey(KeyCode.S)) direction.y -= 1;
        if (Input.GetKey(KeyCode.D)) direction.x += 1;
        if (Input.GetKey(KeyCode.A)) direction.x -= 1;
    }

    private void FixedUpdate()
    {
        if (!stats.IsAlive || finished)
            return;

        Vector3 step = new Vector3(direction.x, 0f, direction.y).normalized;
        Vector3 next = body.position + step * moveSpeed * Time.fixedDeltaTime;
        next.x = Mathf.Clamp(next.x, -movementLimits.x, movementLimits.x);
        next.z = Mathf.Clamp(next.z, -movementLimits.y, movementLimits.y);
        body.MovePosition(next);
    }

    public void TakeDamage(int amount)
    {
        if (!finished)
            stats.TakeDamage(amount);
    }

    public bool TryHeal(int amount)
    {
        if (finished || !stats.IsAlive || stats.Health == stats.MaxHealth)
            return false;

        stats.Heal(amount);
        return true;
    }

    public void ReachFinish()
    {
        finished = stats.IsAlive;
    }

    private void OnGUI()
    {
        if (stats == null)
            return;

        int size = Mathf.Clamp(Screen.height / 32, 16, 42);
        var label = new GUIStyle(GUI.skin.label);
        label.alignment = TextAnchor.MiddleCenter;
        label.fontSize = size;
        label.fontStyle = FontStyle.Bold;
        label.normal.textColor = Color.green;
        GUI.Label(new Rect(0, size * 0.5f, Screen.width, size * 2),
            $"Health: {stats.Health} / {stats.MaxHealth}", label);

        label.normal.textColor = new Color(1f, 0.28f, 0.28f);
        GUI.Label(new Rect(0, Screen.height - size * 2.5f, Screen.width, size * 2),
            "R — Restart", label);

        if (finished)
        {
            label.normal.textColor = Color.white;
            label.fontSize = size * 2;
            GUI.Label(new Rect(0, 0, Screen.width, Screen.height), "You win", label);
        }
    }
}

