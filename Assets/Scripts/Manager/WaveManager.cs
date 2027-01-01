using System;
using UnityEngine;


/// <summary>
/// Items to save in the save system;
/// 
/// -Wave number;
/// -Total unit count in the wave;
/// </summary>

//Manages the current wave;
public class WaveManager : MonoBehaviour
{
    #region Singleton
    public static WaveManager Instance { get; private set; }
    #endregion

    #region Events
    public event EventHandler OnUnitCountChanged;
    #endregion

    [Header("Reference")]
    public LayerMask explosionVulnerableLayers;




    private void Awake()
    {
        Instance = this;

        //Need in Awake because hordeFormation needs to check RespawnableUnitCount in start;
        if (HordeManager.Instance != null) CalculateTotalUnitCountInWave();
        else Debug.LogWarning("Null reference to HordeManager in WaveManager");
    }

    private void Start()
    {
        if (GameManager.Instance != null) GameManager.Instance.OnGameWin += GameManager_OnGameWin;
        else Debug.LogWarning("Null reference to GameManager in WaveManager");
        if (GameManager.Instance != null) GameManager.Instance.OnGameLose += GameManager_OnGameLose;
        else Debug.LogWarning("Null reference to GameManager in WaveManager");
    }

    #region ThisWaveManager
    [SerializeField] private int totalUnitCountInWave = 150;
    private int remainingUnitCountInWave;
    private int remainingRespawnableUnitCount;
    public int RemainingRespawnableUnitCount {
        get 
        {
            return remainingRespawnableUnitCount; 
        }
        set 
        {
            if (value < 0) remainingRespawnableUnitCount = 0;
            else remainingRespawnableUnitCount = value;
        }
    }



    public int GetTotalUnitCountInWave()
    {
        return totalUnitCountInWave;
    }
    public int GetRemainingUnitCountInWave()
    {
        return remainingUnitCountInWave;
    }
    public void DecreaseRemainingUnitCount()
    {
        remainingUnitCountInWave--;
        OnUnitCountChanged?.Invoke(this, EventArgs.Empty);
    }
    #endregion

    #region AllWavesManager
    private int waveNumber = 1;
    public void IncreaseWaveNumber()
    {
        waveNumber++;
        //Save this too;
    }
    public void CalculateTotalUnitCountInWave()
    {
        Debug.Log("Calculated TotalUnit Count In Wave Again");
        //Set Difficulty Mode;
        if (waveNumber < 10) HordeManager.Instance.difficultyMode = HordeManager.DifficultyMode.Easy;
        else if (waveNumber < 20 && waveNumber >= 10) HordeManager.Instance.difficultyMode = HordeManager.DifficultyMode.Medium;
        else if(waveNumber < 35 && waveNumber >= 20) HordeManager.Instance.difficultyMode = HordeManager.DifficultyMode.Hard;
        else HordeManager.Instance.difficultyMode = HordeManager.DifficultyMode.Extreme;


        //Set Total Unit Count
        switch (HordeManager.Instance.difficultyMode)
        {
            default:
            case HordeManager.DifficultyMode.Easy:
                totalUnitCountInWave = UnityEngine.Random.Range(50, 100);
                break;
            case HordeManager.DifficultyMode.Medium:
                totalUnitCountInWave = UnityEngine.Random.Range(100, 150);
                break;
            case HordeManager.DifficultyMode.Hard:
                totalUnitCountInWave = UnityEngine.Random.Range(150, 200);
                break;
            case HordeManager.DifficultyMode.Extreme:
                totalUnitCountInWave = UnityEngine.Random.Range(200, 300);
                break;
        }

        InitializeWave();
    }
    public void InitializeWave()
    {
        RemainingRespawnableUnitCount = remainingUnitCountInWave = totalUnitCountInWave;
    }
    #endregion

    #region SubscribedMethods
    private void GameManager_OnGameWin(object sender, EventArgs e)
    {
        IncreaseWaveNumber();
        CalculateTotalUnitCountInWave();

        OnUnitCountChanged?.Invoke(this, EventArgs.Empty);
    }
    private void GameManager_OnGameLose(object sender, EventArgs e)
    {
        InitializeWave();
        OnUnitCountChanged?.Invoke(this, EventArgs.Empty);
    }
    #endregion
}