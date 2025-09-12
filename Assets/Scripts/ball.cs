using UnityEngine;

public class ball : MonoBehaviour
{
    Rigidbody2D rb;
    public float speed = 6f;
    public Vector2 direction;

    public int brickCount=0;

    public scoreScript score;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        direction = Vector2.one.normalized; // (1,1)
        score = gameObject.FindGameObjectWithTag("logic").GetComponent<scoreManager>();
    }

    void FixedUpdate() // physics timing
    {
        rb.linearVelocity = direction * speed;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Paddle"))
        {
            direction.y = -direction.y;
        }
        else if (collision.gameObject.CompareTag("Brick"))
        {
            direction.y = -direction.y;
            Destroy(collision.gameObject);
            brickCount++;
            score.addScore(1); // 1 means score happened
            Debug.Log("Brick count: " + brickCount);
        }
        else if (collision.gameObject.CompareTag("sideWall"))
        {
            direction.x = -direction.x;
        }

        else if (collision.gameObject.CompareTag("ceiling"))
        {
            direction.y = -direction.y;
        }

        else if (collision.gameObject.CompareTag("floor"))
        {
            Debug.Log("Game Over");
            gameObject.SetActive(false);
            score.addScore(0); // 0 means game over
        }
    }
}

