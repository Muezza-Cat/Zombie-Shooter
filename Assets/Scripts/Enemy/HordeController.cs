using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;

public class HordeController : MonoBehaviour
{
    [Header("Main Horde Settings")]
    public ObjectPooler.PoolKey poolKey;

    [Header("Reference")]
    private NavMeshAgent agent;
    private HordeFormation hordeFormation;

    [Header("LayerMask")]
    [SerializeField] private LayerMask interactableLayer;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        hordeFormation = GetComponent<HordeFormation>();

        pathCorners = new List<Vector3>();
    }


    private void Update()
    {
        PlayerPositionChecker();
    }



    private float navMeshSampleRadius = 2f; //Must be more than half the height of the controller otherwise the navmesh surface won't be found because it samplePosition checks in a sphere of radius 'maxDistance'.
    private Vector3 lastPlayerPosition;

    private float pathUpdateRate = 3f;
    private float timeSinceLastPathCalculation = 0f;

    private List<Vector3> pathCorners;
    private void PlayerPositionChecker()
    {
        if (!agent.isActiveAndEnabled) return;
        
        timeSinceLastPathCalculation += Time.deltaTime;
        if (timeSinceLastPathCalculation < 1f / pathUpdateRate) return;
        timeSinceLastPathCalculation = 0f;

        //Did player move or not;
        bool isPlayerInNavMesh = NavMesh.SamplePosition(HordeManager.Instance.GetPlayerController().transform.position, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas);
        if (isPlayerInNavMesh)
        {
            agent.SetDestination(HordeManager.Instance.GetPlayerController().transform.position);
            pathCorners.Clear();
            pathCorners.AddRange(agent.path.corners);

            lastPlayerPosition = HordeManager.Instance.GetPlayerController().transform.position;
        }
        else
        {
            agent.SetDestination(lastPlayerPosition);
        }
    }

    public ObjectPooler.PoolKey GetPoolKey()
    {
        return poolKey;
    }
    public LayerMask GetInteractableLayers()
    {
        return interactableLayer;
    }
    public HordeFormation GetHordeFormation()
    {
        return hordeFormation;
    }

    public List<Vector3> GetPathCorners()
    {
        return pathCorners;
    }
}
