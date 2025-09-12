using UnityEngine;

public class BallController : MonoBehaviour
{
    public float launchSpeed = 10f;
    public float keepSpeed = 10f;
    public Vector2 initialDirection = new Vector2(0.7f, 1f);

    Rigidbody2D rb;
    bool launched;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
    }

    void Start()
    {
        rb.linearVelocity = Vector2.zero;
    }

    void Update()
    {
        if (!launched && Input.GetKeyDown(KeyCode.Space))
        {
            launched = true;
            rb.linearVelocity = initialDirection.normalized * launchSpeed;
        }
    }

    void FixedUpdate()
    {
        if (!launched) return;

        // Keep speed consistent
        rb.linearVelocity = rb.linearVelocity.normalized * keepSpeed;

        // Nudge shallow angles so the ball doesn't go nearly horizontal
        if (Mathf.Abs(rb.linearVelocity.y) < 0.2f)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, Mathf.Sign(rb.linearVelocity.y == 0 ? 1 : rb.linearVelocity.y) * 0.2f).normalized * keepSpeed;
        }
    }

    void OnCollisionEnter2D(Collision2D col)
    {
        // Small reflect tweak to reduce stuck cases
        rb.linearVelocity = rb.linearVelocity.normalized * keepSpeed;
    }
}
