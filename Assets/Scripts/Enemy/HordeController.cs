using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.Android;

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
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        HordeMovementHandler();
    }



    private float navMeshSampleRadius = 2f; //Must be more than half the height of the controller otherwise the navmesh surface won't be found because it samplePosition checks in a sphere of radius 'maxDistance'.

    private float pathUpdateRate = 3f;
    private float timeSinceLastPathCalculation = 0f;
    private void HordeMovementHandler()
    {
        if (agent == null) return;
        else if (!agent.isActiveAndEnabled) agent.enabled = true;

        timeSinceLastPathCalculation += Time.deltaTime;
        if (timeSinceLastPathCalculation < 1f / pathUpdateRate) return;
        timeSinceLastPathCalculation = 0f;

        //Did player move or not;
        bool isPlayerInNavMesh = NavMesh.SamplePosition(HordeManager.Instance.GetPlayerController().transform.position, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas);
        if (isPlayerInNavMesh)
        {
            agent.SetDestination(HordeManager.Instance.GetPlayerController().transform.position);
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
