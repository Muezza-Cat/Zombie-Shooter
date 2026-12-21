using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class HordeManager : MonoBehaviour
{
    #region Singleton
    public static HordeManager Instance { get; private set; }
    #endregion
    #region Events
    public event Action<HordeFormation, int> OnHordeDead;
    #endregion


    [Header("Reference")]
    [SerializeField] private PlayerController playerController;

    [Header("Horde Settings")]
    public int unitCountInHorde = 25;
    public int rowCountInHorde = 5;
    public int columnCountInHorde = 5;

    public float rowSeparationDistance = 1f;
    public float columnSeparationDistance = 1f;

    

    [Header("Horde List")]
    [SerializeField] private List<Horde_Home> horde_Homes;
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
        //availableHordeControllers = new List<HordeController>();


        foreach (Horde_Home hordeHome in horde_Homes)
        {
            hordeControllers.Add(hordeHome.hordeController);
        }



        foreach (HordeController hordeController in GetHordeControllerList())
        {
            hordeController.GetComponent<HordeFormation>().SetHordeManager(this);
        }

        AssignPoolKeysToHordeControllers();
    }


    private void AssignPoolKeysToHordeControllers()
    {
        //Initialize List;
        if (GetHordeControllerList().Count > Enum.GetValues(typeof(ObjectPooler.PoolKey)).Length * ObjectPooler.poolkeyDistributionCount) 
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
        foreach (HordeController hordeController in GetHordeControllerList())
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
    }



    //Update Limiter
    [SerializeField] private float updateRatePerSec = 10f; //10 times per second
    private float ongoingTimer = 0f;
    private void Update()
    {
        ongoingTimer += Time.deltaTime;
        if (ongoingTimer < 1f / updateRatePerSec) return;
        ongoingTimer = 0f;

        HordeStatusUpdater();
    }




    public void HordeStatusUpdater() //Rules still not set; for eg : if the units are stuck etc.
    {
        if (WaveManager.Instance.RemainingRespawnableUnitCount <= 0) return;

        foreach (Horde_Home hordeHome in horde_Homes)
        {
            if (!hordeHome.hordeController.GetHordeFormation().hasHordeInitialized) continue;
            if (hordeHome.hordeController.GetHordeFormation().units.Count <= 0)
            {
                RespawnHorde(hordeHome.hordeController.GetHordeFormation(), hordeHome.homeTransform);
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

    /*//Under Construction;
    [SerializeField] private int hordeCount;
    private List<HordeController> availableHordeControllers;
    private void HordeCountHandler()
    {
        availableHordeControllers.Clear();

        hordeCount = UnityEngine.Random.Range(1, GetHordeControllerList().Count + 1);

        //Disable all;
        foreach (HordeController hordeController in GetHordeControllerList())
        {
            hordeController.gameObject.SetActive(false);
        }

        //Enable only selective;
        for (int i = 0; i < hordeCount; i++)
        {
            GetHordeControllerList()[i].gameObject.SetActive(true);
            availableHordeControllers.Add(GetHordeControllerList()[i]);
        }
    }*/
}
