using UnityEngine;

//[DefaultExecutionOrder(-10)]

//Manages the current wave;
public class WaveManager : MonoBehaviour
{
    #region Singleton
    public static WaveManager Instance { get; private set; }
    #endregion


    [Header("Reference")]
    public LayerMask explosionVulnerableLayers;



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





    private void Awake()
    {
        Instance = this;

        if (ObjectPooler.Instance == null) 
        {
            Debug.LogError("Object pooler's reference is null");
            return;
        };
        CalculateTotalUnitCountInWave();
    }


    public int GetUnitCountInWave()
    {
        return totalUnitCountInWave;
    }

    public int GetRemainingUnitCount()
    {
        return remainingUnitCountInWave;
    }

    public void UpdateRespawnableUnitCount(int changeCount)
    {
        RemainingRespawnableUnitCount += changeCount;
    }

    public void UpdateRemainingUnitCount()
    {
        remainingUnitCountInWave--;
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
                totalUnitCountInWave = Random.Range(50, 100);
                break;
            case HordeManager.DifficultyMode.Medium:
                totalUnitCountInWave = Random.Range(100, 150);
                break;
            case HordeManager.DifficultyMode.Hard:
                totalUnitCountInWave = Random.Range(150, 200);
                break;
            //case HordeManager.DifficultyMode.Extreme:
            //    totalUnitCountInWave = Random.Range(200, 300);
            //    break;
        }


        if (totalUnitCountInWave > ObjectPooler.Instance.GetTotalUnitCountInThePool()) totalUnitCountInWave = ObjectPooler.Instance.GetTotalUnitCountInThePool();

        InitializeWave();
    }
    private void InitializeWave()
    {
        RemainingRespawnableUnitCount = remainingUnitCountInWave = totalUnitCountInWave;
    }
    #endregion
}