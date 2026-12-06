using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Ball : MonoBehaviour
{
    [SerializeField] public BallsData _data;

    private SpriteRenderer spriteRenderer;
    private Collider2D ballCollider;
    private PhysicsMaterial2D runtimeMaterial;

    public float damage;
    public float health;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ballCollider = GetComponent<Collider2D>();

        damage = _data.Damage;
        health = _data.Health;
    }

    private void Start()
    {
        if (_data == null)
        {
            Debug.LogWarning("BallsData is not assigned on " + gameObject.name, this);
            return;
        }

        spriteRenderer.sprite = _data.Visuals;

        // Spawn in world
        Instantiate(_data.Visuals, transform.position, Quaternion.identity);

        // Print info about weapon
        Debug.Log(_data.Name + " deals: " + _data.Damage);

        // Apply and update physics material from BallsData
        ApplyPhysicsMaterialFromData();
    }

    public void ApplyPhysicsMaterialFromData()
    {
        if (_data == null || _data.PhysicsMaterial == null)
        {
            return;
        }

        // Clone the material so runtime updates do not mutate the ScriptableObject's shared asset
        runtimeMaterial = Instantiate(_data.PhysicsMaterial);
        ballCollider.sharedMaterial = runtimeMaterial;
    }

    public void UpdatePhysicsMaterial(float bounciness, float friction)
    {
        if (runtimeMaterial == null)
        {
            if (_data != null && _data.PhysicsMaterial != null)
            {
                runtimeMaterial = Instantiate(_data.PhysicsMaterial);
                ballCollider.sharedMaterial = runtimeMaterial;
            }
            else
            {
                runtimeMaterial = new PhysicsMaterial2D("RuntimeBallMaterial");
                ballCollider.sharedMaterial = runtimeMaterial;
            }
        }

        runtimeMaterial.bounciness = bounciness;
        runtimeMaterial.friction = friction;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.TryGetComponent(out Block block))
        {
            health = health - block.health;
            if(damage <= 0)
            {
                Destroy(gameObject);
            }
        }
    }

    private void OnDestroy()
    {
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}