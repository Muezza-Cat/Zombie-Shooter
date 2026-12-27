using UnityEngine;

[DefaultExecutionOrder(-10)]
public class WaveManager : MonoBehaviour
{
    #region Singleton
    public static WaveManager Instance { get; private set; }
    #endregion


    [SerializeField] private int waveNumber = 1;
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

    [Header("Reference")]
    public LayerMask explosionVulnerableLayers;


    private void Awake()
    {
        Instance = this;

        RemainingRespawnableUnitCount = remainingUnitCountInWave = totalUnitCountInWave;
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
}
