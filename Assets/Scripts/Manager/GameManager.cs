using System;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance {  get; private set; }
    #endregion


    #region Event
    public event EventHandler OnGameWin;
    public event EventHandler OnGameLose;
    #endregion


    [Header("Reference")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private UnitRemainingCountUI unitRemainingCountUI;

    private void Awake()
    {
        Instance = this;
    }


    private void Start()
    {
        gameState = GameState.MainMenu;
        PauseGame();

        UIManager.Instance.OnTapToPlay += UIManager_OnTapToPlay;

        UIManager.Instance.OnGameRestart += UIManager_OnGameRestart;
        UIManager.Instance.OnNextWave += UIManager_OnNextWave;
        UIManager.Instance.OnReturnToMainMenu += UIManager_OnReturnToMainMenu;
    }

    
    #region Enums
    public enum GameState
    {
        MainMenu,
        TapToPlay,
        GamePlaying,
        GameOver,
    }
    private GameState gameState;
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


    private void Update()
    {
        if (gameState != GameState.GamePlaying) return;

        if (playerController.CurrentHealth <= 0)
        {
            gameState = GameState.GameOver;
            OnGameLose?.Invoke(this, EventArgs.Empty);
            WaveManager.Instance.InitializeWave();
            PauseGame();
        }
        if (WaveManager.Instance.GetRemainingUnitCount() <= 0 && playerController.CurrentHealth > 0)
        {
            gameState = GameState.GameOver;
            OnGameWin?.Invoke(this, EventArgs.Empty);
            PauseGame();
        }

    }

    public void SetGameState(GameState gameState)
    {
        this.gameState = gameState;
    }

    public PlayerController GetPlayerController()
    {
        return playerController;
    }

    #region UIManager_EventSubscription
    private void UIManager_OnPlay(object sender, EventArgs e)
    {
        gameState = GameState.TapToPlay;
        UIManager.Instance.ToggleGameStateWindow(false, true, false, false); //Show InGameUI;
    }
    private void UIManager_OnTapToPlay(object sender, EventArgs e)
    {
        ResumeGame();

        gameState = GameState.GamePlaying;

        UIManager.Instance.ToggleGameStateWindow(false, false, true, false); //Show InGameUI;
        playerController.GetComponentInChildren<Weapon>().ResetAmmo();
    }


    private void UIManager_OnGameRestart(object sender, EventArgs e)
    {
        //Only reset player and the map's position and datas on restart;
        gameState = GameState.TapToPlay;

        HordeManager.Instance.ResetAvailableHordeInWave();
        unitRemainingCountUI.RefreshUnitCountUI();

        ResetPlayer();
        ResetMap();
    }
    private void ResetPlayer()
    {
        if (playerController == null)
        {
            Debug.LogError("playerController is null in GameManager, Cannot reset player in GameManager");
            return;
        }

        playerController.ResetData();

        playerController.enabled = false;
        playerController.transform.position = playerSpawnPoint.transform.position;
        playerController.enabled = true;

        playerController.gameObject.SetActive(true);
    }
    private void ResetMap()
    {
        if (MapManager.Instance == null)
        {
            Debug.LogError("Reference to MapManager is null in GameManager, Cannot reset Map in GameManager");
            return;
        }

        MapManager.Instance.ResetAllBarrels(MapManager.Instance.currentMap);
    }




    private void UIManager_OnReturnToMainMenu(object sender, EventArgs e)
    {
        gameState = GameState.MainMenu;
    }
    private void UIManager_OnNextWave(object sender, EventArgs e)
    {
        gameState = GameState.TapToPlay;
    }
    #endregion
}
