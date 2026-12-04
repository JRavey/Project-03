using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject LaunchPoint;
    [SerializeField] private InputHandler _input;
    [SerializeField] private BallObject _ballObjectPrefab;
    [SerializeField] private BallManager _ballManager;

    [Header("Launch Settings")]
    [SerializeField] private float launchSpeed = 15f;
    [Tooltip("Check this if your LaunchPoint's forward direction is its local UP (green arrow) instead of RIGHT (red arrow).")]
    [SerializeField] private bool useUpAxis = false;

    private void OnEnable()
    {
        if (_input != null)
        {
            _input.TouchEnded += InitializeBall;
        }
    }

    private void OnDisable()
    {
        if (_input != null)
        {
            _input.TouchEnded -= InitializeBall;
        }
    }

    public void InitializeBall(Vector2 touchEndPosition)
    {
        if (LaunchPoint == null || _ballObjectPrefab == null) return;

        // Prevent launching if there are no balls left in the manager
        if (_ballManager != null && !_ballManager.HasBalls())
        {
            return;
        }

        // 1. Spawn at LaunchPoint's position and rotation
        Vector3 spawnPosition = LaunchPoint.transform.position;
        spawnPosition.z = 0f;

        BallObject newBall = Instantiate(_ballObjectPrefab, spawnPosition, LaunchPoint.transform.rotation);

        // 2. Determine the forward direction based on your LaunchPoint's local axis
        Vector2 launchDirection = useUpAxis ? LaunchPoint.transform.up : LaunchPoint.transform.right;

        // 3. Apply velocity to the ball's Rigidbody2D
        if (newBall.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = launchDirection * launchSpeed;
            // Note: If using an older Unity version prior to Unity 6, use: rb.velocity = launchDirection * launchSpeed;
        }
        else
        {
            Debug.LogWarning("BallObject prefab is missing a Rigidbody2D component!");
        }

        // 4. Remove a ball from BallManager after launching
        if (_ballManager != null)
        {
            _ballManager.ConsumeBall();
        }
    }
}