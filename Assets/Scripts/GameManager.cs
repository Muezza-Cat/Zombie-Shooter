using System;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance {  get; private set; }
    #endregion


    #region Event
    public event EventHandler OnWaveDestroyed;
    public event EventHandler OnPlayerDestroyed;
    #endregion

    [Header("Reference")]
    [SerializeField] private PlayerController playerController;

    private void Awake()
    {
        Instance = this;
    }


    private void Start()
    {
        gameState = GameState.MainMenu;
        PauseGame();

        UIManager.Instance.OnTapToPlay += UIManager_OnTapToPlay;
    }


    #region Enums
    public enum GameState
    {
        MainMenu,
        TapToPlay,
        GamePlaying,
        GameOver,
    }
    public GameState gameState;
    #endregion


    private void Update()
    {
        switch (gameState)
        {
            case GameState.MainMenu:
                break;
            case GameState.TapToPlay:
                break;
            case GameState.GamePlaying:
                if (WaveManager.Instance.GetRemainingUnitCount() <= 0)
                {
                    gameState = GameState.GameOver;
                    PauseGame();
                    OnWaveDestroyed?.Invoke(this, EventArgs.Empty);
                }
                else if (playerController.CurrentHealth <= 0f)
                {
                    gameState = GameState.GameOver;
                    PauseGame();
                    OnPlayerDestroyed?.Invoke(this, EventArgs.Empty);   
                }
                break;
            case GameState.GameOver:
                break;
        }
    }



    #region Pause_Resume
    private void PauseGame()
    {
        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        Time.timeScale = 1f;
    }
    #endregion

    public void SetGameState(GameState gameState)
    {
        this.gameState = gameState;
    }

    #region EventSubscription
    private void UIManager_OnTapToPlay(object sender, System.EventArgs e)
    {
        ResumeGame();
        gameState = GameState.GamePlaying;
        UIManager.Instance.OnTapToPlay -= UIManager_OnTapToPlay;
    }
    #endregion
}
