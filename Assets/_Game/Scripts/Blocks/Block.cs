using System;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics()
    {
        _activeBlockCount = 0;
        _isQuittingOrUnloading = false;
    }

    private void Awake()
    {
        health = _data.Health;
        points = _data.Points;
        breakSFX = _data.BreakSFX;
        breakFX = _data.BreakFX;
        _gameScore = FindFirstObjectByType<GameScore>(FindObjectsInactive.Include);
    }

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += HandleSceneUnloaded;
        SceneManager.sceneLoaded += HandleSceneLoaded;

        if (!_isQuittingOrUnloading)
        {
            _activeBlockCount++;
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= HandleSceneUnloaded;
        SceneManager.sceneLoaded -= HandleSceneLoaded;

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

    private static void HandleSceneUnloaded(Scene scene)
    {
        _isQuittingOrUnloading = true;
        _activeBlockCount = 0;
    }

    private static void HandleSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        _isQuittingOrUnloading = false;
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

            // 1. Award points and destroy the block FIRST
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

                if (breakFX != null)
                {
                    Instantiate(breakFX, transform.position, Quaternion.identity);
                }

                if (breakSFX != null)
                {
                    AudioSource.PlayClipAtPoint(breakSFX, transform.position, 1);
                }

                Destroy(gameObject);
            }

            // 2. Destroy the ball AFTER points have already been added
            if (ball.damage <= 0)
            {
                Destroy(ball.gameObject);
            }
        }
    }
}
