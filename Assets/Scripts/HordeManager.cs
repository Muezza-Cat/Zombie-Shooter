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


    [Serializable]
    public class Horde_Home
    {
        public HordeFormation hordeFormation;
        public Transform homeTransform;
    }




    private void Awake()
    {
        Instance = this;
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
        if (WaveManager.Instance.GetRemainingUnitCount() <= 0) return;

        foreach (Horde_Home hordeHome in horde_Homes)
        {
            if (!hordeHome.hordeFormation.hasHordeInitialized) continue;
            if (hordeHome.hordeFormation.units.Count <= 0)
            {
                Debug.Log("Spawned Horde!");
                RespawnHorde(hordeHome.hordeFormation, hordeHome.homeTransform);
            } 
        }
    }


    private void RespawnHorde(HordeFormation hordeFormation, Transform homeTransform)
    {
        int unitCount = (WaveManager.Instance.GetRemainingUnitCount() >= unitCountInHorde) ? unitCountInHorde : WaveManager.Instance.GetRemainingUnitCount();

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
            if (hordeHome.hordeFormation == hordeFormation) return hordeHome.homeTransform;
        }

        return null; //else
    }


    private List<HordeFormation> hordeFormations;
    public List<HordeFormation> GetHordeFormationList()
    {
        foreach (Horde_Home hordeHome in horde_Homes)
        {
            hordeFormations.Add(hordeHome.hordeFormation);
        }

        return hordeFormations;
    }
}
