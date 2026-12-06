using UnityEngine;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    private const string HighScoreKey = "HighScore";

    [Header("Game Date")]
    [SerializeField] private float _tapLimitDuration = 2.5f;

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
        Block.OnAllBlocksDestroyed += HandleGameEnded;

        if (_ballManager != null)
        {
            _ballManager.OnOutOfBalls += HandleGameEnded;
        }
    }

    private void OnDisable()
    {
        Block.OnAllBlocksDestroyed -= HandleGameEnded;

        if (_ballManager != null)
        {
            _ballManager.OnOutOfBalls -= HandleGameEnded;
        }
    }

    private void Start()
    {
        // In case the scene starts with zero active balls and an empty gameBalls list
        if (_ballManager != null && _ballManager.HasNoBallsRemaining())
        {
            HandleGameEnded();
        }
    }

    private void HandleGameEnded()
    {
        if (_gameEnded)
        {
            return;
        }

        _gameEnded = true;

        if (_gameHUDController != null)
        {
            if (_gameScore != null)
            {
                int finalScore = _gameScore.Score;
                int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);

                if (finalScore > savedHighScore)
                {
                    savedHighScore = finalScore;
                    PlayerPrefs.SetInt(HighScoreKey, savedHighScore);
                    PlayerPrefs.Save();
                }

                _gameHUDController.UpdateEndScore(finalScore);
                _gameHUDController.UpdateHighScore(savedHighScore);
            }

            _launcherInput.enabled = false;
            _gameHUDController.DisplayGameEndedMenu();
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