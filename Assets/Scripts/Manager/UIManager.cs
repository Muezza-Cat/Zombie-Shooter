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
    public event EventHandler OnReturnToMainMenu;
    public event EventHandler OnNextWave;
    public event EventHandler OnGamePause;
    public event EventHandler OnGameResume;
    #endregion


    [Header("MainMenu Container")]
    [SerializeField] private Transform mainMenuContainer;
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private Button creditsButton;

    [Header("UI Windows")]
    [SerializeField] private Transform tapToPlayWindow;
    [SerializeField] private Transform inGameUIWindow;
    [SerializeField] private Transform gameOverWindow;

    [Header("Victory Template")]
    [SerializeField] private Transform victoryTemplate;
    [SerializeField] private Transform defeatTemplate;

    [Header("GameOverWindow Buttons")]
    [SerializeField] private Button nextButton; //Ad
    [SerializeField] private Button restartButton; //Ad;
    [SerializeField] private Button mainMenuButton; //No Ad

    [Header("Components")]
    private TextMeshProUGUI gameOverWindowResultText;

    [Header("Strings")]
    private const string VICTORY_TEXT = "Victory";
    private const string DEFEAT_TEXT = "Defeat";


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
                ToggleGameStateWindow(false, true, false, false);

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


        //Testing
        nextButton.onClick.AddListener(() =>
        {
            playButton.onClick.Invoke();
            ToggleGameStateWindow(false, true, false, false);

            OnNextWave?.Invoke(this, EventArgs.Empty);

            MapManager.Instance.SwitchMap(MapManager.Map.Hill); //Testing
        });
        restartButton.onClick.AddListener(() =>
        {
            playButton.onClick.Invoke();
            ToggleGameStateWindow(false, true, false, false);

            OnGameRestart?.Invoke(this, EventArgs.Empty);
        });
        mainMenuButton.onClick.AddListener(() =>
        {
            ToggleGameStateWindow(true, false, false, false);
            OnReturnToMainMenu?.Invoke(this, EventArgs.Empty);
        });

        //TapToPlay & InGameUI disable;
        ToggleGameStateWindow(true, false, false, false);
    }



    #region Toggle_Window_Methods
    //All in one method; always 3 false and one true;
    public void ToggleGameStateWindow(bool showMainMenuWindow, bool showTapToPlayWindow, bool showInGameUIWindow, bool showGameOverWindow)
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
    public void ToggleGameOverButtons(bool showMainMenuButton, bool showNextButton, bool showRestartButton)
    {
        if (mainMenuButton == null || nextButton == null || restartButton == null)
        {
            Debug.LogError("null reference to gameOver buttons in UIManager");
            return;
        }

        mainMenuButton.gameObject.SetActive(showMainMenuButton);
        nextButton.gameObject.SetActive(showNextButton);
        restartButton.gameObject.SetActive(showRestartButton);
    }
    /*public void ToggleMainMenuWindow(bool showWindow)
    {
        if (mainMenuContainer == null)
        {
            Debug.LogError("null reference to mainMenuContainer window in UIManager");
            return;
        }
        mainMenuContainer.gameObject.SetActive(showWindow);
    }
    public void ToggleTapToPlayWindow(bool showWindow)
    {
        if (tapToPlayWindow == null) 
        {
            Debug.LogError("null reference to TapToPlay window in UIManager");
            return;
        }
        tapToPlayWindow.gameObject.SetActive(showWindow);
    }
    public void ToggleInGameUIWindow(bool showWindow)
    {
        if (inGameUIWindow == null) 
        {
            Debug.LogError("null reference to inGameUI window in UIManager");
            return;
        }
        inGameUIWindow.gameObject.SetActive(showWindow);
    }
    public void ToggleGameOverWindow(bool showWindow)
    {
        if (gameOverWindow == null) 
        {
            Debug.LogError("null reference to gameover window in UIManager");
            return;
        }
        gameOverWindow.gameObject.SetActive(showWindow);
    }*/
    #endregion

    #region EventSubscription
    private void InputManager_TouchStarted(InputAction.CallbackContext obj) //On Touch when play is pressed not before that
    {
        //MainMenu & TapToPlay disabled;
        ToggleGameStateWindow(false, false, true, false);

        OnTapToPlay?.Invoke(this, EventArgs.Empty);

        InputManager.Instance.GetCustomInputSystem().Touch.Touch.started -= InputManager_TouchStarted;
    }


    //Possible reasons for game over;
    //Show game over window on both;
    private void GameManager_OnGameWin(object sender, EventArgs e)
    {
        //Show Victory Template;
        ToggleGameStateWindow(false, false, false, true);
        ToggleGameOverButtons(true, true, false);
        gameOverWindowResultText.text = VICTORY_TEXT;
    }
    private void GameManager_OnGameLose(object sender, EventArgs e)
    {
        //Show Defeat Template;
        ToggleGameStateWindow(false, false, false, true);
        ToggleGameOverButtons(true, false, true);
        gameOverWindowResultText.text = DEFEAT_TEXT;
    }
    #endregion
}
