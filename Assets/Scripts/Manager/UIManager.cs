using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using System;
using UnityEngine.InputSystem;
using TMPro;





public class UIManager : MonoBehaviour
{
    #region Singleton
    public static UIManager Instance { get; private set; }
    #endregion

    #region Events
    public event EventHandler OnTapToPlay;

    public event EventHandler OnPlay;

    public event EventHandler OnGameRestart;
    public event EventHandler OnNextWave;

    public event EventHandler OnGamePause;
    public event EventHandler OnGameResume;
    #endregion

    #region Enums
    public enum GameWindow
    {
        MainMenu,
        TapToPlay,
        Gameplay,
        GameOver,
    }
    public enum GameOverButtons
    {
        Next,
        Restart,
    }
    #endregion

    #region Fields
    [Header("MainMenu Container")]
    [SerializeField] private Transform mainMenuContainer;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button creditsButton;
    [SerializeField] private Button openWeaponShopButton;

    [Header("UI Windows")]
    [SerializeField] private Transform tapToPlayWindow;
    [SerializeField] private Transform inGameUIWindow;
    [SerializeField] private Transform gameOverWindow;
    [SerializeField] private Transform weaponShopWindow;

    [Header("Victory Template")]
    [SerializeField] private Transform victoryTemplate;
    [SerializeField] private Transform defeatTemplate;

    [Header("GameOverWindow Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button restartButton; //Ad and Reward button also leads to the main menu;

    [Header("Components")]
    private TextMeshProUGUI gameOverWindowResultText;

    [Header("Strings")]
    private const string VICTORY_TEXT = "Victory";
    private const string DEFEAT_TEXT = "Defeat";
    #endregion

    private void Awake()
    {
        Instance = this;

        if (gameOverWindow != null)
        {
            gameOverWindowResultText = gameOverWindow.GetComponentInChildren<TextMeshProUGUI>();
        }
    }



    private void Start()
    {
        GameManager.Instance.OnGameWin += GameManager_OnGameWin;
        GameManager.Instance.OnGameLose += GameManager_OnGameLose;


        playButton.transform.DOMoveY(playButton.GetComponent<RectTransform>().sizeDelta.y + 50f, 2f).OnComplete(() =>
        {
            playButton.onClick.AddListener(() =>
            {
                OnPlay?.Invoke(this, EventArgs.Empty);  
                ToggleGameStateWindow(GameWindow.TapToPlay);

                InputManager.Instance.GetCustomInputSystem().Touch.Touch.started += InputManager_TouchStarted;
            });
        }).SetUpdate(true);
        quitButton.transform.DOMoveX((Screen.width / 2) - quitButton.GetComponent<RectTransform>().sizeDelta.x - 100f, 3f).OnComplete(() =>
        {
            quitButton.onClick.AddListener(() =>
            {
                //Under Construction;
            });
        }).SetUpdate(true);
        creditsButton.transform.DOMoveX((Screen.width / 2) + creditsButton.GetComponent<RectTransform>().sizeDelta.x + 100f, 3f).OnComplete(() =>
        {
            creditsButton.onClick.AddListener(() =>
            {
                //Under Construction;
            });
        }).SetUpdate(true);


        
        nextButton.onClick.AddListener(() =>
        {
            playButton.onClick.Invoke();
            ToggleGameStateWindow(GameWindow.TapToPlay);

            OnNextWave?.Invoke(this, EventArgs.Empty);
        });
        restartButton.onClick.AddListener(() =>
        {
            playButton.onClick.Invoke();
            ToggleGameStateWindow(GameWindow.TapToPlay);

            OnGameRestart?.Invoke(this, EventArgs.Empty);
        });


        //Under Construction Open Weapon Shop Button;   
        openWeaponShopButton.onClick.AddListener(() =>
        {
            weaponShopWindow.gameObject.SetActive(true);
        });


        ToggleGameStateWindow(GameWindow.MainMenu);
    }



    #region Toggle_Window_Methods
    public void ToggleGameStateWindow(GameWindow window)
    {
        switch (window)
        {
            case GameWindow.MainMenu:
                ShowWindow(true, false, false, false);
                break;
            case GameWindow.TapToPlay:
                ShowWindow(false, true, false, false);
                break;
            case GameWindow.Gameplay:
                ShowWindow(false, false, true, false);  
                break;
            case GameWindow.GameOver:
                ShowWindow(false, false, false, true);
                break;
        }
    }
    private void ShowWindow(bool showMainMenuWindow, bool showTapToPlayWindow, bool showInGameUIWindow, bool showGameOverWindow)
    {
        if (mainMenuContainer == null || tapToPlayWindow == null || inGameUIWindow == null || gameOverWindow == null)
        {
            Debug.LogError("null reference to gamestate windows in UIManager");
            return;
        }

        mainMenuContainer.gameObject.SetActive(showMainMenuWindow);
        tapToPlayWindow.gameObject.SetActive(showTapToPlayWindow);
        inGameUIWindow.gameObject.SetActive(showInGameUIWindow);
        gameOverWindow.gameObject.SetActive(showGameOverWindow);
    }


    public void ToggleGameOverButtons(GameOverButtons button)
    {
        switch (button)
        {
            default:
            case GameOverButtons.Restart:
                ShowGameOverButton(false, true);
                break;
            case GameOverButtons.Next:
                ShowGameOverButton(true, false);
                break;
        }
    }
    private void ShowGameOverButton(bool showNextButton, bool showRestartButton)
    {
        if (nextButton == null || restartButton == null)
        {
            Debug.LogError("null reference to gameOver buttons in UIManager");
            return;
        }

        nextButton.gameObject.SetActive(showNextButton);
        restartButton.gameObject.SetActive(showRestartButton);
    }
    #endregion

    #region EventSubscription
    private void InputManager_TouchStarted(InputAction.CallbackContext obj) //On Touch when play is pressed not before that
    {
        //MainMenu & TapToPlay disabled;
        ToggleGameStateWindow(GameWindow.Gameplay);

        OnTapToPlay?.Invoke(this, EventArgs.Empty);

        InputManager.Instance.GetCustomInputSystem().Touch.Touch.started -= InputManager_TouchStarted;
    }


    //Possible reasons for game over;
    //Show game over window on both;
    private void GameManager_OnGameWin(object sender, EventArgs e)
    {
        //Show Victory Template;
        ToggleGameStateWindow(GameWindow.GameOver);
        ToggleGameOverButtons(GameOverButtons.Next);
        gameOverWindowResultText.text = VICTORY_TEXT;

    }
    private void GameManager_OnGameLose(object sender, EventArgs e)
    {
        //Show Defeat Template;
        ToggleGameStateWindow(GameWindow.GameOver);
        ToggleGameOverButtons(GameOverButtons.Restart);
        gameOverWindowResultText.text = DEFEAT_TEXT;
    }
    #endregion
}
