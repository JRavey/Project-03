using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Block : MonoBehaviour
{
    public static event Action OnAllBlocksDestroyed;

    private static int _activeBlockCount = 0;
    private static bool _isQuittingOrUnloading = false;

    [SerializeField] public BlocksData _data;

    private AudioClip breakSFX;
    public float health { get; private set; }
    public float points { get; private set; }

    private GameScore _gameScore;
    private bool _isDestroyed;
    private ParticleSystem breakFX;

    private void Awake()
    {
        health = _data.Health;
        points = _data.Points;
        breakSFX = _data.BreakSFX;
        breakFX = _data.BreakFX;
        _gameScore = FindFirstObjectByType<GameScore>();
    }

    private void OnEnable()
    {
        if (!_isQuittingOrUnloading)
        {
            _activeBlockCount++;
        }
    }

    private void OnDisable()
    {
        if (_isQuittingOrUnloading)
        {
            return;
        }

        _activeBlockCount = Mathf.Max(0, _activeBlockCount - 1);

        if (_activeBlockCount == 0 && gameObject.scene.isLoaded)
        {
            OnAllBlocksDestroyed?.Invoke();
        }
    }

    private void OnApplicationQuit()
    {
        _isQuittingOrUnloading = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (_isDestroyed) return;

        if (collision.gameObject.TryGetComponent(out Ball ball))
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

            if (health <= 0)
            {
                _isDestroyed = true;
                int scoreValue = Mathf.RoundToInt(points);

                if (_gameScore != null)
                {
                    _gameScore.AddScore(scoreValue);
                }
                else
                {
                    Debug.LogWarning("No GameScore found in scene.", this);
                }

                Instantiate(breakFX, transform.position, Quaternion.identity);
                AudioSource.PlayClipAtPoint(breakSFX, transform.position, 1);
                Destroy(gameObject);
            }
        }
    }
}