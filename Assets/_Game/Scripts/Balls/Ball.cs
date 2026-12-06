using System;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D), typeof(Rigidbody2D))]
public class Ball : MonoBehaviour
{
    public static event Action OnAnyBallCountChanged;
    public static int ActiveSceneBallCount { get; private set; }

    private static bool _isQuittingOrUnloading = false;

    [SerializeField] public BallsData _data;

    [Header("Stuck Cleanup")]
    [SerializeField] private float _maxStuckTime = 3f;
    [SerializeField] private float _minMoveSpeed = 0.05f;

    private SpriteRenderer spriteRenderer;
    private Collider2D ballCollider;
    private Rigidbody2D rb;
    private PhysicsMaterial2D runtimeMaterial;

    private float _stuckTimer;
    private Vector2 _lastPosition;

    public float damage;
    public float health;
    private AudioClip hitSFX;
    private AudioClip destorySFX;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        ballCollider = GetComponent<Collider2D>();
        rb = GetComponent<Rigidbody2D>();

        hitSFX = _data.HitSFX;
        destorySFX = _data.DestorySFX;
        damage = _data.Damage;
        health = _data.Health;
        _lastPosition = rb.position;
    }

    private void OnEnable()
    {
        if (_isQuittingOrUnloading)
        {
            return;
        }

        ActiveSceneBallCount++;
        OnAnyBallCountChanged?.Invoke();
    }

    private void OnDisable()
    {
        if (_isQuittingOrUnloading)
        {
            return;
        }

        ActiveSceneBallCount = Mathf.Max(0, ActiveSceneBallCount - 1);
        OnAnyBallCountChanged?.Invoke();
    }

    private void OnApplicationQuit()
    {
        _isQuittingOrUnloading = true;
    }

    private void Start()
    {
        if (_data == null)
        {
            Debug.LogWarning("BallsData is not assigned on " + gameObject.name, this);
            return;
        }

        spriteRenderer.sprite = _data.Visuals;
        Debug.Log(_data.Name + " deals: " + _data.Damage);
        ApplyPhysicsMaterialFromData();
    }

    private void FixedUpdate()
    {
        float displacement = Vector2.Distance(rb.position, _lastPosition);
        float speedFromDisplacement = displacement / Time.fixedDeltaTime;
        float currentSpeed = Mathf.Max(rb.linearVelocity.magnitude, speedFromDisplacement);

        _lastPosition = rb.position;

        if (currentSpeed <= _minMoveSpeed)
        {
            _stuckTimer += Time.fixedDeltaTime;

            if (_stuckTimer >= _maxStuckTime)
            {
                Destroy(gameObject);
            }
        }
        else
        {
            _stuckTimer = 0f;
        }
    }

    public void ApplyPhysicsMaterialFromData()
    {
        if (_data == null || _data.PhysicsMaterial == null)
        {
            return;
        }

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
        AudioSource.PlayClipAtPoint(hitSFX, transform.position, 1);
    }

    private void OnDestroy()
    {
        AudioSource.PlayClipAtPoint(destorySFX, transform.position, .5f);
        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }
    }
}