using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;




[DefaultExecutionOrder(-10)]
public class HordeManager : MonoBehaviour
{
    #region Singleton
    public static HordeManager Instance { get; private set; }
    #endregion
    #region Events
    public event Action<HordeFormation, int> OnHordeDead;
    #endregion


    public enum DifficultyMode
    {
        Easy = 0,
        Medium,
        Hard,
        Extreme,
    }
    public DifficultyMode difficultyMode;


    [Header("Reference")]
    [SerializeField] private PlayerController playerController;

    [Header("Horde Settings")]
    public int unitCountInHorde = 25;
    public int rowCountInHorde = 5;
    public int columnCountInHorde = 5;

    public float rowSeparationDistance = 1f;
    public float columnSeparationDistance = 1f;

    public float doomTime = 2f;

    [Tooltip("The Values of these variables must be changed when new unit types are introduced.")]
    [SerializeField] private int minPoolKeyIndex = 0;
    [SerializeField] private int maxPoolKeyIndexForEasyMode = 0;
    [SerializeField] private int maxPoolKeyIndexForMediumMode = 1;
    [SerializeField] private int maxPoolKeyIndexForHardMode = 2;
    [SerializeField] private int maxPoolKeyIndexForExtremeMode = 3;


    [Header("Horde List")]
    [SerializeField] private List<Horde_Home> horde_Homes;
    [SerializeField] private List<ObjectPooler.PoolKey> rangedUnitPoolKeys;
    private List<PoolKey_KeyCount> poolkey_KeyCounts;

    [Header("LayerMask")]
    public LayerMask enemyLayer;

    [Serializable]
    public class Horde_Home
    {
        public HordeController hordeController;
        public Transform homeTransform;
    }

    [Serializable]
    public class PoolKey_KeyCount
    {
        public ObjectPooler.PoolKey poolKey;
        public int keyCount;
    }




    private void Awake()
    {
        Instance = this;

        poolkey_KeyCounts = new List<PoolKey_KeyCount>();
        hordeControllers = new List<HordeController>();
        availableHordeControllers = new List<HordeController>();
        playerPositionHistory = new Queue<Vector3>();

        playerPositionHistoryCount = Mathf.FloorToInt(1 / Time.fixedDeltaTime);


        foreach (Horde_Home hordeHome in horde_Homes)
        {
            hordeHome.hordeController.gameObject.SetActive(false);
            hordeControllers.Add(hordeHome.hordeController);
        }


        //Refresh the values for the new wave;
        GetAvailableHordeControllers();
        foreach (HordeController hordeController in /*GetHordeControllerList()*/ availableHordeControllers)
        {
            hordeController.GetComponent<HordeFormation>().SetHordeManager(this);
            hordeController.gameObject.SetActive(true);
        }


        PoolKeyDistributor();


    }

    private void Start()
    {
        //Testing;
        enemyUnits = new List<EnemyUnit>();
        enemyUnits = ObjectPooler.Instance.GetEnemyUnitsInTheSceneList();
        enemyUnitCount = enemyUnits.Count;
        sqrPersonalSpaceRadii = 0.6f * 0.6f;
    }

    /*BASIC PLAN FOR UPGRADE;
     * Reorder the UnitTypes on the basis of difficulty and then assign them based on difficulty of the wave;
     * if wave number is less than 'x' then it's easy so just distribute the first 'n1' key group
     * if wave number is less than 'y' but more than or equal to 'x' then it's medium difficulty. so, let them distribute 'n2' key group
     * if wave number is less than 'z' but more than or equal to 'y' then it's hard difficulty. so, let them distribute 'n3' key group
     * if wave number is more than or equal to 'z' then it's extreme difficulty. so, let them only use the hardest unit types in the inventory;
     */




    /*private void AssignPoolKeysToHordeControllers()
    {
        if (availableHordeControllers.Count > Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length * ObjectPooler.poolkeyDistributionCount) 
        {
            Debug.LogError("More HordeController in the scene than available keys, please add more poolkeys or increase the poolkeyDistributionCount");
            return;
        }

        poolkey_KeyCounts.Clear();
        foreach (ObjectPooler.PoolKey poolkey in Enum.GetValues(typeof(ObjectPooler.PoolKey)))
        {
            poolkey_KeyCounts.Add(new PoolKey_KeyCount() { poolKey = poolkey, keyCount = ObjectPooler.poolkeyDistributionCount });
        }

        //Assigning Random PoolKey;
        foreach (HordeController hordeController in availableHordeControllers)
        {
            while (true)
            {
                int randomPoolKeyIndex = UnityEngine.Random.Range(0, Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length);

                if (poolkey_KeyCounts[randomPoolKeyIndex].keyCount <= 0) continue;

                hordeController.poolKey = poolkey_KeyCounts[randomPoolKeyIndex].poolKey;
                poolkey_KeyCounts[randomPoolKeyIndex].keyCount--;
                break;
            }
        }
    }*/

    private int playerPositionHistoryCount;
    private Queue<Vector3> playerPositionHistory;

    private void FixedUpdate()
    {
        playerPositionHistory.Enqueue(playerController.transform.position);

        if (playerPositionHistory.Count > playerPositionHistoryCount) playerPositionHistory.Dequeue();
    }


    //Update Limiter
    [SerializeField] private float updateRatePerSec = 10f; //10 times per second
    private float ongoingTimer = 0f;
    private void Update()
    {
        PushFellowsTooClose();

        ongoingTimer += Time.deltaTime;
        if (ongoingTimer < 1f / updateRatePerSec) return;
        ongoingTimer = 0f;

        HordeStatusUpdater();
    }

    #region PoolKey_Distributor Method
    private void PoolKeyDistributor()
    {
        if (availableHordeControllers.Count > Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length * ObjectPooler.poolkeyDistributionCount)
        {
            Debug.LogError("More HordeController in the scene than available keys, please add more poolkeys or increase the poolkeyDistributionCount");
            return;
        }

        switch (difficultyMode)
        {
            default:
            case DifficultyMode.Easy:
                PoolKeyAssigner(minPoolKeyIndex, maxPoolKeyIndexForEasyMode);
                break;
            case DifficultyMode.Medium:
                PoolKeyAssigner(minPoolKeyIndex, maxPoolKeyIndexForMediumMode);
                break;
            case DifficultyMode.Hard:
                PoolKeyAssigner(minPoolKeyIndex, maxPoolKeyIndexForHardMode);
                break;
        }
        //NOTE : ONLY ASSIGN THE STARTING KEYS BECAUSE THEY ARE THE WEAK UNITS;

    }
    private void PoolKeyAssigner(int minPoolKeyIndex, int maxPoolKeyIndex)
    {
        //Safety check;
        if (maxPoolKeyIndex > Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length) maxPoolKeyIndex = Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length;
        if (minPoolKeyIndex < 0) maxPoolKeyIndex = 0;



        //Still needs safety check if hordeController count is more than the available key count for this difficulty;
        poolkey_KeyCounts.Clear();
        foreach (ObjectPooler.PoolKey poolkey in Enum.GetValues(typeof(ObjectPooler.PoolKey)))
        {
            poolkey_KeyCounts.Add(new PoolKey_KeyCount() { poolKey = poolkey, keyCount = ObjectPooler.poolkeyDistributionCount });
        }

        //Assigning Random PoolKey;
        foreach (HordeController hordeController in availableHordeControllers)
        {
            while (true)
            {
                int randomPoolKeyIndex = UnityEngine.Random.Range(minPoolKeyIndex, maxPoolKeyIndex + 1);

                if (poolkey_KeyCounts[randomPoolKeyIndex].keyCount <= 0) continue;

                hordeController.poolKey = poolkey_KeyCounts[randomPoolKeyIndex].poolKey;
                poolkey_KeyCounts[randomPoolKeyIndex].keyCount--;
                break;
            }
        }
    }
    #endregion



    public void HordeStatusUpdater() //Rules still not set; for eg : if the units are stuck etc.
    {
        if (WaveManager.Instance.RemainingRespawnableUnitCount <= 0) return;

        /*foreach (Horde_Home hordeHome in horde_Homes)
        {
            if (!hordeHome.hordeController.GetHordeFormation().hasHordeInitialized) continue;
            if (hordeHome.hordeController.GetHordeFormation().units.Count <= 0)
            {
                RespawnHorde(hordeHome.hordeController.GetHordeFormation(), hordeHome.homeTransform);
            } 
        }*/

        foreach (HordeController hordeController in availableHordeControllers)
        {
            if (!hordeController.GetHordeFormation().hasHordeInitialized) continue;
            if (hordeController.GetHordeFormation().units.Count <= 0)
            {
                RespawnHorde(hordeController.GetHordeFormation(), GetHomeTransform(hordeController.GetHordeFormation()));
            }
        }
    }


    private void RespawnHorde(HordeFormation hordeFormation, Transform homeTransform)
    {
        int unitCount = (WaveManager.Instance.RemainingRespawnableUnitCount >= unitCountInHorde) ? unitCountInHorde : WaveManager.Instance.RemainingRespawnableUnitCount;

        hordeFormation.GetComponent<NavMeshAgent>().enabled = false;
        hordeFormation.transform.position = homeTransform.position;

        OnHordeDead?.Invoke(hordeFormation, unitCount); //unitCount = how many troops to spawn? ;

        hordeFormation.GetComponent<NavMeshAgent>().enabled = true;
    }


    public PlayerController GetPlayerController()
    {
        return playerController;
    }
    public Vector3 GetPreviousPlayerPosition()
    {
        return playerPositionHistory.Peek();
    }
    public Queue<Vector3> GetPlayerPositionHistory()
    {
        return playerPositionHistory;
    }


    public List<ObjectPooler.PoolKey> GetRangedUnitPoolKeys()
    {
        return rangedUnitPoolKeys;
    }
    public Transform GetHomeTransform(HordeFormation hordeFormation)
    {
        foreach (Horde_Home hordeHome in horde_Homes)
        {
            if (hordeHome.hordeController.GetHordeFormation() == hordeFormation) return hordeHome.homeTransform;
        }

        return null; //else
    }


    private List<HordeController> hordeControllers;
    public List<HordeController> GetHordeControllerList()
    {
        return hordeControllers;
    }


    //Horde Controllers for this wave;
    private int hordeCount;
    private List<HordeController> availableHordeControllers;
    private void GetAvailableHordeControllers()
    {
        availableHordeControllers.Clear();

        switch (difficultyMode)
        {
            default:
            case DifficultyMode.Easy:
                hordeCount = (maxPoolKeyIndexForEasyMode + 1) * ObjectPooler.poolkeyDistributionCount;
                break;
            case DifficultyMode.Medium:
                hordeCount = (maxPoolKeyIndexForMediumMode + 1) * ObjectPooler.poolkeyDistributionCount;
                break;
            case DifficultyMode.Hard:
                hordeCount = (maxPoolKeyIndexForHardMode + 1) * ObjectPooler.poolkeyDistributionCount;
                break;
        }

        //Enable only selective;
        for (int i = 0; i < hordeCount; i++)
        {
            availableHordeControllers.Add(GetHordeControllerList()[i]);
        }
    }
    /*private void GetAvailableHordeControllers()
    {
        availableHordeControllers.Clear();

        hordeCount = UnityEngine.Random.Range(1, GetHordeControllerList().Count + 1);

        //Enable only selective;
        for (int i = 0; i < hordeCount; i++)
        {
            availableHordeControllers.Add(GetHordeControllerList()[i]);
        }
    }*/
    //Testing
    private float sqrPersonalSpaceRadii;
    private int enemyUnitCount;

    private List<EnemyUnit> enemyUnits;
    protected void PushFellowsTooClose()
    {
        //enemyUnitCount must be changed to the active units in the scene ASAP; not all in the pool must be included here;
        for (int i = 0; i < enemyUnitCount; i++)
        {
            if (!enemyUnits[i].isActiveAndEnabled) continue;
            for (int j = 0; j < enemyUnitCount; j++)
            {
                if (j == i || !enemyUnits[j].isActiveAndEnabled) continue;

                Vector3 pushDirection = (enemyUnits[j].transform.position - enemyUnits[i].transform.position);

                if (pushDirection.sqrMagnitude > sqrPersonalSpaceRadii) continue;

                float sqrPushDistance = sqrPersonalSpaceRadii - pushDirection.sqrMagnitude;

                if (!enemyUnits[j].isOnEdge) enemyUnits[j].Push(pushDirection.normalized * Mathf.Sqrt(sqrPersonalSpaceRadii), Mathf.Sqrt(sqrPushDistance));
            }
        }
    }
}
