using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    [Header("Game Date")]
    [SerializeField] private float _tapLimitDuration = 2.5f;
    [SerializeField] private float _endScoreSettleDelay = 0.1f;

    [Header("Dependencies")]
    [SerializeField] public Unit _playerUnitPrefab;
    [SerializeField] public Transform _playerUnitSpawnLocation;
    [SerializeField] public UnitSpawner _unitSpawner;
    [SerializeField] public InputBroadcaster _input;
    [SerializeField] public GameHUDController _gameHUDController;
    [SerializeField] public GameScore _gameScore;
    [SerializeField] public BallManager _ballManager;
    [SerializeField] public RotateToInput2D _launcherInput;

    private bool _gameEnded = false;
    private bool _endSequenceQueued = false;
    private float _lastScoreTime = 0f;

    public bool IsGameEnded => _gameEnded;
    public float TapLimitDuration => _tapLimitDuration;
    public Unit PlayerUnitPrefab => _playerUnitPrefab;
    public Transform PlayerUnitSpawnLocation => _playerUnitSpawnLocation;
    public UnitSpawner UnitSpawner => _unitSpawner;
    public InputBroadcaster Input => _input;
    public GameHUDController GameHUDController => _gameHUDController;
    public GameScore GameScore => _gameScore;
    public BallManager BallManager => _ballManager;

    private void OnEnable()
    {
        Block.OnAllBlocksDestroyed += QueueGameEnded;
        GameScore.OnScored += HandleScoreUpdated;

        if (_ballManager != null)
        {
            _ballManager.OnOutOfBalls += QueueGameEnded;
        }
    }

    private void OnDisable()
    {
        Block.OnAllBlocksDestroyed -= QueueGameEnded;
        GameScore.OnScored -= HandleScoreUpdated;

        if (_ballManager != null)
        {
            _ballManager.OnOutOfBalls -= QueueGameEnded;
        }
    }

    private void Start()
    {
        if (_ballManager != null && _ballManager.HasNoBallsRemaining())
        {
            QueueGameEnded();
        }
    }

    private void HandleScoreUpdated(int newScore)
    {
        _lastScoreTime = Time.unscaledTime;
    }

    private void QueueGameEnded()
    {
        if (_gameEnded || _endSequenceQueued)
        {
            return;
        }

        _endSequenceQueued = true;
        StartCoroutine(FinalizeGameEndedWhenSettled());
    }

    private IEnumerator FinalizeGameEndedWhenSettled()
    {
        // Wait at least one frame so same-frame score calls run
        yield return null;

        while (Time.unscaledTime - _lastScoreTime < _endScoreSettleDelay)
        {
            yield return null;
        }

        HandleGameEnded();
    }

    private void HandleGameEnded()
    {
        if (_gameEnded)
        {
            return;
        }

        _gameEnded = true;
        _endSequenceQueued = false;

        if (_launcherInput != null)
        {
            _launcherInput.enabled = false;
        }

        if (_gameHUDController != null)
        {
            int finalScore = _gameScore != null ? _gameScore.Score : 0;
            int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

            if (finalScore > savedHighScore)
            {
                savedHighScore = finalScore;
                //PlayerPrefs.SetInt(HighScoreKey, savedHighScore);
                //PlayerPrefs.Save();
            }

            //_gameHUDController.UpdateEndScore(finalScore);
            //_gameHUDController.UpdateHighScore(savedHighScore);
            //_gameHUDController.DisplayGameEndedMenu();
        }
    }

    public void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    public void LoadLevel(string levelName)
    {
        SceneManager.LoadScene(levelName);
    }
}