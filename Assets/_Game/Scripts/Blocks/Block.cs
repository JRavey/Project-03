using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Block : MonoBehaviour
{
    [SerializeField] public BlocksData _data;

    public float health;

    private void Awake()
    {
        health = _data.Health;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Ball ball))
        {
            float startHealth = health;
            float startBallDamage = ball.damage;
            health = health - startBallDamage;
            ball.damage -= startHealth;
            if (ball.damage <= 0)
            {
                Destroy(ball.gameObject);
            }
            Debug.Log(health);
            if(health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
