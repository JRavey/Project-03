using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Block : MonoBehaviour
{
    [SerializeField] public BlocksData _data;

    private float health;

    private void Awake()
    {
        health = _data.Health;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.TryGetComponent(out Ball ball))
        {
            health = health - ball.damage;
            Debug.Log(health);
            if(health <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
