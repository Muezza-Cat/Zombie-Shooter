using System.Collections.Generic;
using System;
using UnityEngine;
using NUnit.Framework;




public class ObjectPooler : MonoBehaviour
{
    #region Singleton
    public static ObjectPooler Instance { get; private set; }
    #endregion


    [SerializeField] private List<GameObject> enemyUnitTypes; //Prefabs of enemy initialized via inspector;

    //Set Manually based on the elements of the enemyUnitTypes list;
    public enum PoolKey
    {
        UnitType_1 = 0,
        UnitType_2,
        UnitType_3,
    }
    private int poolKeysCount;

    public const int poolkeyDistributionCount = 2; //Important : how many hordes get the same poolkey at maximum;


    private Dictionary<PoolKey, Queue<EnemyUnit>> UnitsPool;




    [SerializeField] private int unitCountInAPool = 25;
    private void Awake()
    {
        Instance = this;
        enemyUnits = new List<EnemyUnit>();

        poolKeysCount = Enum.GetValues(typeof(PoolKey)).Length;

        if (enemyUnitTypes.Count > poolKeysCount) enemyUnitTypes.RemoveRange(poolKeysCount, enemyUnitTypes.Count - poolKeysCount);
        InitializePool();
    }



    private void InitializePool()
    {
        UnitsPool = new Dictionary<PoolKey, Queue<EnemyUnit>>();

        foreach (PoolKey poolKey in Enum.GetValues(typeof(PoolKey)))
        {
            Queue<EnemyUnit> queue = new Queue<EnemyUnit>();

            for (int i = 0; i < unitCountInAPool * poolkeyDistributionCount; i++)
            {
                EnemyUnit unit = Instantiate(enemyUnitTypes[(int)poolKey], Vector3.zero, Quaternion.identity).GetComponent<EnemyUnit>();
                enemyUnits.Add(unit);
                unit.ToggleActivity(false);
                queue.Enqueue(unit);
            }

            UnitsPool.Add(poolKey, queue);
        }
    }


    public EnemyUnit SpawnUnit(PoolKey poolKey, Vector3 spawnPosition)
    {
        EnemyUnit unitToSpawn = UnitsPool[poolKey].Dequeue();
        unitToSpawn.SetSpawnPosition(spawnPosition);
        unitToSpawn.ToggleActivity(true);
        return unitToSpawn;
    }

    public void DespawnUnit(PoolKey poolKey, EnemyUnit unitToDespawn)
    {
        if (UnitsPool[poolKey].Contains(unitToDespawn)) return;

        WaveManager.Instance.UpdateRemainingUnitCount();

        UnitsPool[poolKey].Enqueue(unitToDespawn);   
        unitToDespawn.ToggleActivity(false);
        unitToDespawn.SetSpawnPosition(Vector3.zero);
    }

    //Accessors Methods
    public int GetUnitCountInAPool()
    {
        return unitCountInAPool;
    }

    private int totalUnitCountInPool;
    private List<EnemyUnit> enemyUnits;
    public int GetTotalUnitCountInThePool()
    {
        for (int i = 0; i < Enum.GetValues(typeof(PoolKey)).Length * 2; i++)
        {
            for (int j = 0; j < unitCountInAPool; j++)
            {
                totalUnitCountInPool++;
            }
        }

        return totalUnitCountInPool;
    }

    public List<EnemyUnit> GetEnemyUnitsInTheSceneList()
    {
        return enemyUnits;
    }
}
