using System;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance {  get; private set; }
    #endregion


    #region Event
    public event EventHandler OnWinUI;
    public event EventHandler OnLoseUI;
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
        WaveManager.Instance.OnWaveDestroyed += WaveManager_OnWaveDestroyed;
        playerController.OnPlayerDead += PlayerController_OnPlayerDead;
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

    //Update Wave Data;
    


    public void SetGameState(GameState gameState)
    {
        this.gameState = gameState;
    }

    #region EventSubscription
    private void UIManager_OnTapToPlay(object sender, System.EventArgs e)
    {
        ResumeGame();

        gameState = GameState.GamePlaying;

        UIManager.Instance.ToggleGameStateWindow(false, false, true, false); //Show InGameUI;
    }

    private void PlayerController_OnPlayerDead()
    {
        gameState = GameState.GameOver;

        PauseGame();

        OnLoseUI?.Invoke(this, EventArgs.Empty);
    }

    private void WaveManager_OnWaveDestroyed()
    {
        gameState = GameState.GameOver;
        PauseGame();

        OnWinUI?.Invoke(this, EventArgs.Empty);

        VictoryAchieved();
    }
    private void VictoryAchieved()
    {
        WaveManager.Instance.IncreaseWaveNumber();
        WaveManager.Instance.CalculateTotalUnitCountInWave();
    }
    #endregion
}
