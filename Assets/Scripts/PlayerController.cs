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

        GUI.Box(new Rect(12, 12, 310, 78), "CAPSULE RUN");
        GUI.Label(new Rect(24, 36, 290, 22), "Health: " + stats.Health + " / " + stats.MaxHealth);
        string message = "WASD: move to the gold tile     R: restart";
        if (finished) message = "Finish reached!     R: play again";
        else if (!stats.IsAlive) message = "Out of health!     R: try again";
        GUI.Label(new Rect(24, 59, 290, 22), message);
    }
}

