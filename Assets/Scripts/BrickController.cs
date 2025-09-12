using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class BrickController : MonoBehaviour
{
    public int hitPoints = 1;

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Break when hit by the ball (tag "Ball") or any circle collider (the ball)
        if (collision.gameObject.CompareTag("Ball") || collision.collider is CircleCollider2D)
        {
            hitPoints--;
            if (hitPoints <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
