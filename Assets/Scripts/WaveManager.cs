using UnityEngine;

[DefaultExecutionOrder(-10)]
public class WaveManager : MonoBehaviour
{
    #region Singleton
    public static WaveManager Instance { get; private set; }
    #endregion


    [SerializeField] private int waveNumber = 1;
    [SerializeField] private int totalUnitCountInWave = 150;
    [SerializeField] private int remainingRespawnableUnitCount;
    [SerializeField] private int remainingUnitCountInWave;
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

        totalUnitCountInWave = remainingUnitCountInWave = RemainingRespawnableUnitCount = UnitCountInThisWave();
    }


    private int UnitCountInThisWave()
    {
        return Random.Range(20, 25);
    }

    private void RefreshWaveData()
    {
        remainingUnitCountInWave = 150; //Needs Update;
    }



    public int GetRemainingUnitCount()
    {
        return RemainingRespawnableUnitCount;
    }
    

    public void UpdateRespawnableUnitCount()
    {
        RemainingRespawnableUnitCount--;
    }

    public void UpdateRemainingUnitCount()
    {
        remainingUnitCountInWave--;
    }
}
