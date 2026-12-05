using UnityEngine;

public class BallLauncher : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject LaunchPoint;
    [SerializeField] private InputHandler _input;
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
        if (LaunchPoint == null || _ballManager == null || !_ballManager.HasBalls())
        {
            return;
        }

        // Read the next Ball prefab from BallManager before consuming it
        Ball nextBallPrefab = _ballManager.PeekNextBall();
        if (nextBallPrefab == null)
        {
            Debug.LogWarning("Next entry in BallManager.gameBalls is null.");
            _ballManager.ConsumeBall();
            return;
        }

        // 1. Spawn at LaunchPoint's position and rotation
        Vector3 spawnPosition = LaunchPoint.transform.position;
        spawnPosition.z = 0f;

        Ball spawnedBall = Instantiate(nextBallPrefab, spawnPosition, LaunchPoint.transform.rotation);

        // Optional: access BallObject if your prefab has both Ball and BallObject
        if (spawnedBall.TryGetComponent<BallObject>(out BallObject ballObject))
        {
            // Configure BallObject here if needed (e.g., ballObject.Initialize(spawnedBall._data))
        }

        // 2. Determine the forward direction based on your LaunchPoint's local axis
        Vector2 launchDirection = useUpAxis ? LaunchPoint.transform.up : LaunchPoint.transform.right;

        // 3. Apply velocity to the spawned ball's Rigidbody2D
        if (spawnedBall.TryGetComponent<Rigidbody2D>(out Rigidbody2D rb))
        {
            rb.linearVelocity = launchDirection * launchSpeed;
        }
        else
        {
            Debug.LogWarning("Spawned Ball prefab is missing a Rigidbody2D component!", spawnedBall);
        }

        // 4. Remove the launched ball from BallManager
        _ballManager.ConsumeBall();
    }
}