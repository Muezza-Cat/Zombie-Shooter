using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class HordeFormation : MonoBehaviour
{
    private HordeManager hordeManager;
    [HideInInspector] public HordeController hordeController;
    

    [Header("Important List")]
    [System.NonSerialized] public List<Vector3> unitPositions;
    [System.NonSerialized] public List<EnemyUnit> units;

    [Header("Property")]
    public bool hasHordeInitialized = false;


    private void Awake()
    {
        hordeManager = HordeManager.Instance;
        hordeController = GetComponent<HordeController>();

        unitPositions = new List<Vector3>();
        units = new List<EnemyUnit>();
    }


    private void OnEnable()
    {
        hordeManager.OnHordeDead += HordeManager_OnHordeDead;
    }
    private void OnDisable()
    {
        hordeManager.OnHordeDead -= HordeManager_OnHordeDead;
    }

    private void Start()
    {
        //hordeManager = HordeManager.Instance;
        PositionInitializer();

        if (units.Count == 0)
        {
            Debug.Log("HordeFormation setting false");
            this.gameObject.SetActive(false);
        }
    }


    private void Update()
    {
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        AssignUnitPosition();      
    }



    //New Position Initializer
    private float zPos;
    private float xPos;
    private float nextColumnStartingPoint;
    private void PositionInitializer()
    {
        unitPositions.Clear();

        Vector3 position;
        for (int row = 0; row > -hordeManager.rowCountInHorde; row--)
        {
            zPos = row * hordeManager.rowSeparationDistance;

            for (int column = 0; column < hordeManager.columnCountInHorde; column++)
            {
                if (row >= 0) //For first row
                {
                    xPos = column * hordeManager.columnSeparationDistance;
                    if (column > Mathf.FloorToInt(hordeManager.columnCountInHorde / 2)) xPos = (Mathf.FloorToInt(hordeManager.columnCountInHorde / 2) - column) * hordeManager.columnSeparationDistance;
                }
                else //other rows except first;
                {
                    if (nextColumnStartingPoint <= 0f) xPos = nextColumnStartingPoint + column * hordeManager.columnSeparationDistance;
                    if (nextColumnStartingPoint > 0f) xPos = nextColumnStartingPoint - column * hordeManager.columnSeparationDistance; 
                }

                position = new Vector3(xPos, 0f, zPos);
                unitPositions.Add(position);

                if (units.Count >= hordeManager.unitCountInHorde || WaveManager.Instance.RemainingRespawnableUnitCount <= 0) continue;
                //Don't spawn units more than what is allowed per horde.
                InitializeHorde(position);
            }

            nextColumnStartingPoint = xPos;
        }

        hasHordeInitialized = true;
    }


    [Header("Unit Settings")]
    [SerializeField] private float crestMoveSpeed = 3f;
    [SerializeField] private float troughMoveSpeed = 6f;

    private void InitializeHorde(Vector3 position)
    {
        Vector3 worldPosition = transform.TransformPoint(position);

        EnemyUnit unit = ObjectPooler.Instance.SpawnUnit(hordeController.poolKey, worldPosition, this);
        unit.InitializeUnit(this, Random.Range(crestMoveSpeed, troughMoveSpeed));

        AddUnit(unit);

        WaveManager.Instance.RemainingRespawnableUnitCount--;
    }
    private void AssignUnitPosition()
    {
        for (int i = 0; i < units.Count; i++)
        {
            if (i >= hordeManager.unitCountInHorde) return;

            Vector3 worldPosition = transform.TransformPoint(unitPositions[i]);
            units[i].UpdatePosition(worldPosition);
        }
    }
    public void ReassembleHorde(int unitCount)
    {
        for (int i = 0; i < unitCount; i++)
        {
            InitializeHorde(unitPositions[i]);
        }
    }
    public void AddUnit(EnemyUnit unitToAdd)
    {
        if (!units.Contains(unitToAdd)) units.Add(unitToAdd);
    }
    public void RemoveUnit(EnemyUnit unitToRemove)
    {
        if (units.Contains(unitToRemove)) units.Remove(unitToRemove);
    }

    /// <summary>
    /// To Add and Remove a unit successfully;
    /// 
    /// To Add:
    /// -first spawn from object pooler and then add in units list;
    /// 
    /// To Remove:
    /// -first despawn it and then remove it from units list along with unsubscribing events;
    /// </summary>



    #region HordeReset
    public void ClearHorde(bool resetHordePosition)
    {
        while(units.Count > 0)
        {
            EnemyUnit unit = units[units.Count - 1];

            ObjectPooler.Instance.DespawnUnit(hordeController.poolKey, unit, this);
            RemoveUnit(unit);
        }

        if (resetHordePosition) ResetHordePosition();
    }
    private void ResetHordePosition()
    {
        GetComponent<NavMeshAgent>().enabled = false;
        transform.position = HordeManager.Instance.GetHomeTransform(this).position;
        GetComponent<NavMeshAgent>().enabled = true;
    }
    public void FillHorde()
    {
        if (unitPositions == null || unitPositions.Count == 0) return;

        int unitCountToSpawn = HordeManager.Instance.unitCountInHorde - units.Count;
        for (int i = 0; i < unitCountToSpawn; i++)
        {
            if (WaveManager.Instance.RemainingRespawnableUnitCount <= 0) return;

            EnemyUnit unit = ObjectPooler.Instance.SpawnUnit(hordeController.poolKey, transform.TransformPoint(unitPositions[i]), this);
            AddUnit(unit);

            WaveManager.Instance.RemainingRespawnableUnitCount--;
        }
    }
    #endregion
    #region Event_Subscriptions
    public void Unit_OnUnitDead(EnemyUnit enemyUnit, bool isUnitKilled)
    {
        if (isUnitKilled) WaveManager.Instance.DecreaseRemainingUnitCount();
        else WaveManager.Instance.RemainingRespawnableUnitCount++;

        ObjectPooler.Instance.DespawnUnit(hordeController.poolKey, enemyUnit, this);
        RemoveUnit(enemyUnit);
    }

    private void HordeManager_OnHordeDead(HordeFormation hordeFormation, int unitCount)
    {
        if (this != hordeFormation) return;

        ReassembleHorde(unitCount);
    }
    #endregion
}
