using System;
using UnityEngine;


public class GameManager : MonoBehaviour
{
    #region Singleton
    public static GameManager Instance {  get; private set; }
    #endregion


    #region Event
    public event EventHandler<OnGameWinEventArgs> OnGameWin;
    public event EventHandler<OnGameLoseEventArgs> OnGameLose;
    #endregion

    [Serializable]
    public class OnGameWinEventArgs : EventArgs
    {
        public int money;
    }

    [Serializable]
    public class OnGameLoseEventArgs : EventArgs
    {
        public int money;
    }   

    [Header("Reference")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Transform playerSpawnPoint;
    [SerializeField] private UnitCounterUI unitRemainingCountUI;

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
    }

    
    #region Enums
    public enum GameState
    {
        MainMenu,
        TapToPlay,
        GamePlaying, //also Resumed
        Paused,
        GameOver,
    }
    public GameState gameState { get; set; }
    #endregion



    #region Pause_Resume
    private void PauseGame()
    {
        gameState = GameState.Paused;
    }

    private void ResumeGame()
    {
        gameState = GameState.GamePlaying;
    }
    #endregion


    private void Update()
    {
        if (gameState != GameState.GamePlaying) return;

        if (playerController.CurrentHealth <= 0)
        {
            gameState = GameState.GameOver;
            OnGameLose?.Invoke(this, new OnGameLoseEventArgs() { money = WaveManager.Instance.GetTotalUnitCountInWave() - WaveManager.Instance.GetRemainingUnitCountInWave() });
            PauseGame();
        }
        if (WaveManager.Instance.GetRemainingUnitCountInWave() <= 0 && playerController.CurrentHealth > 0)
        {
            gameState = GameState.GameOver;
            OnGameWin?.Invoke(this, new OnGameWinEventArgs() { money = WaveManager.Instance.GetTotalUnitCountInWave()});
            PauseGame();
        }

    }

    public PlayerController GetPlayerController()
    {
        return playerController;
    }

    #region UIManager_EventSubscription
    private void UIManager_OnPlay(object sender, EventArgs e)
    {
        gameState = GameState.TapToPlay;
    }
    private void UIManager_OnTapToPlay(object sender, EventArgs e)
    {
        ResumeGame();
        gameState = GameState.GamePlaying;
        playerController.GetComponentInChildren<PlayerWeapon>().ResetAmmo();
    }


    private void UIManager_OnGameRestart(object sender, EventArgs e)
    {
        //Only reset player and the map's position and datas on restart;
        gameState = GameState.TapToPlay;

        HordeManager.Instance.ResetAvailableHordeInWave();

        ResetPlayer();
        ResetMap();
    }
    private void UIManager_OnNextWave(object sender, EventArgs e)
    {
        gameState = GameState.TapToPlay;

        ResetPlayer();
        MapManager.Instance.SwitchMap(MapManager.Map.Hill); //Testing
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


    #endregion
}
