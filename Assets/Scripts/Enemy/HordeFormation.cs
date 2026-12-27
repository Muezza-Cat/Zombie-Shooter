using System.Collections.Generic;
using UnityEngine;


public class HordeFormation : MonoBehaviour
{
    private HordeManager hordeManager;
    [HideInInspector] public HordeController hordeController;
    

    [Header("Important List")]
    public List<Vector3> unitPositions;
    public List<EnemyUnit> units;

    [Header("Property")]
    public bool hasHordeInitialized = false;


    private void Awake()
    {
        hordeController = GetComponent<HordeController>();

        unitPositions = new List<Vector3>();
        units = new List<EnemyUnit>();
    }

    private void Start()
    {
        //hordeManager = HordeManager.Instance;
        PositionInitializer();

        if (units.Count == 0) this.gameObject.SetActive(false);
    }

    private void OnEnable()
    {
        hordeManager.OnHordeDead += HordeManager_OnHordeDead;
    }




    //Old Position Initializer
    /*private void InitializePositions()
    {
        //Try to keep the units count in row and column odd for symmetrical shaped horde;

        Vector3 position;
        for (int i = 0; i < unitCountInRow; i++)
        {
            //xPos : 0, 1, 2, -1, -2
            float xPos = i;
            if (i > Mathf.FloorToInt(unitCountInRow / 2))
            {
                xPos = Mathf.FloorToInt(unitCountInRow / 2) - i;
            }

            for (int j = 0; j < unitCountInColumn; j++)
            {
                //zPos : 0, 1, 2, -1, -2
                float zPos = j;
                if (j > Mathf.FloorToInt(unitCountInColumn / 2))
                {
                    zPos = Mathf.FloorToInt(unitCountInColumn / 2) - j;
                }

                position = new Vector3(xPos * rowSeparation, 0f, zPos * columnSeparation);
                unitPositions.Add(position);

                EnemyUnit unit = Instantiate(zombiePrefab, position, Quaternion.identity).GetComponent<EnemyUnit>();
                units.Add(unit);
            }
        }
    }*/


    //New Position Initializer
    float zPos;
    float xPos;
    float nextColumnStartingPoint;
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

    private void Update()
    {
        AssignUnitPosition();      
    }


    /*private void AddStartingUnits(Vector3 position)
    {
        if (units.Count >= startingUnitsCount) return;

        EnemyUnit unit = Instantiate(zombiePrefab, transform.TransformPoint(position), Quaternion.identity).GetComponent<EnemyUnit>();
        units.Add(unit);
        unit.InitializeUnit(this, Random.Range(crestHP, troughHP), position, Random.Range(crestMoveSpeed, troughMoveSpeed));
    }*/



    private void ReassembleHorde(int unitCount)
    {
        for (int i = 0; i < unitCount; i++)
        {
            if (i >= ObjectPooler.Instance.GetUnitCountInAPool()) break; //No more spawning than there is available in the pool;

            InitializeHorde(unitPositions[i]);
        }
    }


    [Header("Unit Settings")]
    [SerializeField] private float crestMoveSpeed = 3f;
    [SerializeField] private float troughMoveSpeed = 6f;

    private void InitializeHorde(Vector3 position)
    {
        Vector3 worldPosition = transform.TransformPoint(position);

        EnemyUnit unit = ObjectPooler.Instance.SpawnUnit(hordeController.poolKey, worldPosition);
        unit.OnUnitDead += Unit_OnUnitDead;
        unit.InitializeUnit(this, Random.Range(crestMoveSpeed, troughMoveSpeed));

        AddUnit(unit);

        WaveManager.Instance.UpdateRespawnableUnitCount(-1); //1 less unit is respawnable;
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



    public void AddUnit(EnemyUnit unitToAdd)
    {
        if (!units.Contains(unitToAdd)) units.Add(unitToAdd);
    }

    public void RemoveUnit(EnemyUnit unitToRemove)
    {
        if (units.Contains(unitToRemove))
        {
            units.Remove(unitToRemove);
        }
    }

    private void Unit_OnUnitDead(EnemyUnit enemyUnit, bool isUnitKilled)
    {
        if (isUnitKilled) WaveManager.Instance.UpdateRemainingUnitCount();
        else WaveManager.Instance.UpdateRespawnableUnitCount(+1);

        RemoveUnit(enemyUnit);
        enemyUnit.OnUnitDead -= Unit_OnUnitDead;
        ObjectPooler.Instance.DespawnUnit(hordeController.poolKey, enemyUnit, isUnitKilled);
    }

    private void HordeManager_OnHordeDead(HordeFormation hordeFormation, int unitCount)
    {
        if (this != hordeFormation) return;

        ReassembleHorde(unitCount);
    }


    public void SetHordeManager(HordeManager hordeManager)
    {
        this.hordeManager = hordeManager;
        Debug.Log("Set HordeManager in: " + this.gameObject.name);
    }
}
