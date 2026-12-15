using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    [SerializeField] private Health playerHealth;

    public bool IsGameOver { get; private set; }

    public event Action OnGameOver;

    private void OnEnable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied += HandlePlayerDied;
        }
    }

    private void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnDied -= HandlePlayerDied;
        }

        if (IsGameOver)
        {
            GameTimeManager.SetPaused(TimePauseReason.GameOver, false);
        }
    }

    private void HandlePlayerDied()
    {
        if (IsGameOver)
            return;

        IsGameOver = true;

        GameTimeManager.SetPaused(TimePauseReason.GameOver, true);

        OnGameOver?.Invoke();
    }

    public void RestartGame()
    {
        GameTimeManager.ResetAll();

        Scene currentScene =
            SceneManager.GetActiveScene();

        SceneManager.LoadScene(currentScene.buildIndex);
    }
}
