using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    #region Serialized Fields

    [Header("Injected Dependencies")]
    [SerializeField] private PlayerHealthSystem _healthSystem;
    [SerializeField] private PlayerMovementController _movementController;
    [SerializeField] private ObstacleSpawner _obstacleSpawner;

    [Header("Game Over UI")]
    [SerializeField] private GameObject _gameOverPanel;

    #endregion

    #region Unity Lifecycle

    private void Awake()
    {
        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(false);
        }
    }

    private void OnEnable()
    {
        if (_healthSystem != null)
        {
            _healthSystem.OnPlayerDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (_healthSystem != null)
        {
            _healthSystem.OnPlayerDied -= HandlePlayerDied;
        }
    }

    #endregion

    #region Public Methods

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    #endregion

    #region Private Methods

    private void HandlePlayerDied()
    {
        if (_movementController != null)
        {
            _movementController.enabled = false;
        }

        if (_obstacleSpawner != null)
        {
            _obstacleSpawner.enabled = false;
        }

        if (_gameOverPanel != null)
        {
            _gameOverPanel.SetActive(true);
        }
    }

    #endregion
}