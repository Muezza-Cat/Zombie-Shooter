using UnityEngine;
using UnityEngine.AI;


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
    }


    private void Update()
    {
        PlayerPositionChecker();
    }



    private float navMeshSampleRadius = 2f; //Must be more than half the height of the controller otherwise the navmesh surface won't be found because it samplePosition checks in a sphere of radius 'maxDistance'.
    private void PlayerPositionChecker()
    {
        if (!agent.isActiveAndEnabled) return;

        bool isPlayerInNavMesh = NavMesh.SamplePosition(HordeManager.Instance.GetPlayerController().transform.position, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas);
        if (isPlayerInNavMesh)
        {
            agent.SetDestination(HordeManager.Instance.GetPlayerController().transform.position);
        }
        else
        {
            //Do Nothing;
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
}
