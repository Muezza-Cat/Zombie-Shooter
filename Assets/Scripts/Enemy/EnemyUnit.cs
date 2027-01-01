using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;



public abstract class EnemyUnit : MonoBehaviour, IDamageable
{
    #region Events
    public event Action<EnemyUnit, bool> OnUnitDead; //Events are implicitly public;
    public event Action OnHealthChanged;
    #endregion

    #region Fields
    [Header("Reference")]
    protected CapsuleCollider unitCollider;
    protected HordeFormation hordeFormation;
    protected ParticleSystem bulletParticleSystem;

    [Header("Unit Settings")]
    [SerializeField] protected float fullHealth;
    [SerializeField] protected float damageAmount = 1f;

    protected float currentHealth;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected float attackRange = 11f;

    [Header("Movement Settings")]
    protected Vector3 targetPosition;

    protected bool freezeMovement = false;
    protected bool canMove;

    [SerializeField] private float castRadius = 0.5f; //Radius of the capsule cast;
    [SerializeField] private float castDistance = 0.5f; //Capsule cast distance;

    [SerializeField] private float crestSpeed = 6.5f;
    [SerializeField] private float troughSpeed = 4.5f;

    private float minRequiredSpeedMultiplier = 0.4f;

    [Header("Rotation Settings")]
    private float rotChangeDistance = 6f;
    private float completeAngle = 360f;

    [Header("Knockback Settings")]
    protected Vector3 knockbackDirection = Vector3.zero;
    protected Vector3 endPosition;

    protected float freezeTime = 1f;
    protected float elapsedFreezeTime = 0f;
    #endregion


    protected virtual void Awake()
    {
        unitCollider = GetComponent<CapsuleCollider>();  
        hordeFormation = GetComponent<HordeFormation>();
        bulletParticleSystem = GetComponentInChildren<ParticleSystem>();
    }

    protected virtual void Start()
    {
        SetRandomSpeed();
        minMovementToAvoidDoom = moveSpeed * minRequiredSpeedMultiplier; //Min 20% of moveSpeed;
    }
    protected virtual void OnEnable()
    {
        currentHealth = fullHealth;

        isStuck = false;
        isOnEdge = false;
        freezeMovement = false;

        SetRandomSpeed();

        doomTimer = 0f;
        totalDistanceTravelled = 0f;
        timeSinceLastPositionEnqueue = 0f;

        knockbackDirection = Vector3.zero;
        endPosition = Vector3.zero;
        targetPosition = Vector3.zero;

        minMovementToAvoidDoom = moveSpeed * minRequiredSpeedMultiplier; //Min 20% of moveSpeed;
    }

    protected virtual void Update()
    {
        IndependentRotationHandler();

        CalculateDistanceTravelled();
        StuckUnitHandler();
    }

    #region Common_Methods
    protected void IndependentMovementHandler(bool isRanged, Action knockbackForce)
    {
        if (freezeMovement) //Freeze Movement;
        {
            if (knockbackDirection != Vector3.zero) knockbackForce?.Invoke();

            elapsedFreezeTime += Time.deltaTime;
            if (elapsedFreezeTime < freezeTime) return;
            elapsedFreezeTime = 0f;

            freezeMovement = false;
        }

        if (!isRanged)
        {
            MoveRemake_NavMeshRaycast();
            return;
        }

        float sqrDstToPlayer = (HordeManager.Instance.GetPlayerController().transform.position - transform.position).sqrMagnitude;
        if (sqrDstToPlayer > attackRange * attackRange) MoveRemake_NavMeshRaycast();
    }


    public bool isOnEdge = false;
    private void MoveRemake_NavMeshRaycast()
    {
        //using NavMesh.Raycast;  
        // use ProjectOnPlane coz it gives us a slided version of the vector;
        Vector3 targetDir = targetPosition - transform.position;
        targetDir.y = 0f;

        if (targetDir.sqrMagnitude < 0.1f * 0.1f) return;
        targetDir.Normalize();

        if (NavMesh.Raycast(transform.position, transform.position + targetDir, out NavMeshHit hit1, NavMesh.AllAreas))
        {
            isOnEdge = true;

            Vector3 slidingDir = Vector3.ProjectOnPlane(targetDir, hit1.normal);
            slidingDir.y = 0f;
            slidingDir.Normalize();

            if (slidingDir.sqrMagnitude < 0.01f) //If hits the navmesh straight dead 90 degrees;
            {
                //Start doom timer or move in some direction;
            }

            if (!NavMesh.Raycast(transform.position, transform.position + slidingDir, out NavMeshHit hit2, NavMesh.AllAreas))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + slidingDir, Time.deltaTime * moveSpeed);
            }
            else if (!NavMesh.Raycast(transform.position, transform.position + -slidingDir, out NavMeshHit hit3, NavMesh.AllAreas))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + -slidingDir, Time.deltaTime * moveSpeed);
            }
        }
        else
        {
            Vector3 moveDirAfterPush = pushDirection * pushDistance + targetDir * moveSpeed;

            transform.position += moveDirAfterPush * Time.deltaTime;

            isOnEdge = false;
        }

        pushDirection = Vector3.zero;
    }


    #region OlderMoveMethods
    /*private void Move2()
    {
        Vector3 dirToTargetPos = targetPosition - transform.position;
        dirToTargetPos.y = 0f;

        Vector3 forwardVelocity = Vector3.zero;
        if (dirToTargetPos.sqrMagnitude > 0.2f * 0.2f)
        {
            forwardVelocity = dirToTargetPos.normalized * moveSpeed;
        }

        Vector3 pushMovement = pushDirection * 1f;
        Vector3 finalMovement = pushMovement + forwardVelocity;

        transform.position += finalMovement * Time.deltaTime;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
        {
            transform.position = new Vector3(hit.position.x, transform.position.y, hit.position.z);
        }

        pushDirection = Vector3.zero;   
    }*/
    /*private void Move1()
    {
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        Vector3 p1 = transform.position + Vector3.up * +0.3f;
        Vector3 p2 = transform.position + Vector3.up * -0.3f;
        canMove = !Physics.CapsuleCast(p1, p2, castRadius, moveDirection, out RaycastHit hit, castDistance, hordeFormation.hordeController.GetInteractableLayers());

        if (canMove)
        {
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * moveSpeed);
            unitCollider.enabled = true;
        }
        //Only if the way is not clear;
        else
        {
            Vector3 rightToNormal = Vector3.Cross(hit.normal, Vector3.up).normalized;
            Vector3 leftToNormal = -rightToNormal;


            //Check Right;
            if (Vector3.Dot(rightToNormal, moveDirection) >= 0.02f
            && !Physics.CapsuleCast(p1, p2, castRadius - 0.2f, rightToNormal, castDistance, hordeFormation.hordeController.GetInteractableLayers()))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + rightToNormal, Time.deltaTime * moveSpeed);
                //doomTimer = 0f;
            }

            //Check Left;
            else if (Vector3.Dot(leftToNormal, moveDirection) >= 0.02f
            && !Physics.CapsuleCast(p1, p2, castRadius - 0.2f, leftToNormal, castDistance, hordeFormation.hordeController.GetInteractableLayers()))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + leftToNormal, Time.deltaTime * moveSpeed);
                //doomTimer = 0f;
            }
            else
            {
                //Don't move;
                //Doom timer still yet to be installed;
            }
        }
    }*/
    #endregion


    protected void IndependentRotationHandler()
    {
        Vector3 dirToTargetPos = targetPosition - transform.position;
        Vector3 lookDir = (dirToTargetPos.sqrMagnitude >= rotChangeDistance * rotChangeDistance) ? dirToTargetPos : HordeManager.Instance.GetPlayerController().transform.position - transform.position;

        if (lookDir.sqrMagnitude > 0.001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(lookDir), completeAngle * Time.deltaTime);
    }

    public void InitializeUnit(HordeFormation hordeFormation, float moveSpeed)
    {
        unitPositionHistory.Clear();
        currentHealth = fullHealth;

        this.hordeFormation = hordeFormation;
        this.moveSpeed = moveSpeed;

        SetRandomSpeed();

        isStuck = false;
        isOnEdge = false;
        freezeMovement = false;

        minMovementToAvoidDoom = moveSpeed * minRequiredSpeedMultiplier; //Min 20% of moveSpeed;

        knockbackDirection = Vector3.zero;
        endPosition = Vector3.zero;
        targetPosition = Vector3.zero;
    }
    public void UpdatePosition(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }

    public void SetSpawnPosition(Vector3 spawnPosition)
    {
        this.gameObject.transform.position = spawnPosition;
    }
    protected void SetRandomSpeed()
    {
        moveSpeed = UnityEngine.Random.Range(troughSpeed, crestSpeed);
    }

    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    public float GetFullHealth()
    {
        return fullHealth;
    }
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    public bool IsActive()
    {
        return this.gameObject.activeSelf;
    }

    public void ToggleActivity(bool enable)
    {
        this.gameObject.SetActive(enable);
    }

    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        OnHealthChanged?.Invoke();
        if (currentHealth <= 0f)
        {
            Death(true);
        }
    }
    private void Death(bool isUnitKilled)
    {
        //Still need to Add Audio, Animation etc.
        OnUnitDead?.Invoke(this, isUnitKilled);
        this.gameObject.SetActive(false);
    }

    public void FreezeUnitMovement(float freezeTime, Vector3 knockbackDirection, Vector3 explosivePosition, float explosionRange)
    {
        this.knockbackDirection = knockbackDirection;
        endPosition = transform.position + knockbackDirection * (explosionRange - (transform.position - new Vector3(explosivePosition.x, transform.position.y, explosivePosition.z)).magnitude);

        freezeMovement = true;
        this.freezeTime = freezeTime;
    }
    public void ApplyKnockbackForce()
    {
        //if (NavMesh.SamplePosition(transform.position + knockbackDirection * navmeshRaycastDistance, out NavMeshHit hit, 1.5f, NavMesh.AllAreas))
        if (!NavMesh.Raycast(transform.position, transform.position + knockbackDirection * 10f * Time.deltaTime, out NavMeshHit hit, NavMesh.AllAreas))
        {
            transform.position = Vector3.MoveTowards(transform.position, endPosition, Time.deltaTime * 5f);
        }
    }
    #endregion



    private Vector3 pushDirection;
    private float pushDistance;
    //The closer they are, the more is the push;
    public void Push(Vector3 pushDirection, float pushDistance)
    {
        if (!NavMesh.Raycast(transform.position, transform.position + pushDirection * pushDistance * Time.deltaTime, out NavMeshHit hit, NavMesh.AllAreas))
        {
            this.pushDirection += pushDirection;
            this.pushDirection.y = 0f;

            this.pushDistance = pushDistance;
        }
    }


    //Testing
    private Queue<Vector3> unitPositionHistory = new Queue<Vector3>();
    private int positionSampleCount = 8;
    private float timeSinceLastPositionEnqueue = 0f;
    protected float totalDistanceTravelled = 0f;
    private float minMovementToAvoidDoom; // needs automated calculation;
    private bool isStuck = false;
    private void CalculateDistanceTravelled()
    {
        timeSinceLastPositionEnqueue += Time.deltaTime;
        if (timeSinceLastPositionEnqueue < 1f / positionSampleCount) return;
        timeSinceLastPositionEnqueue = 0f;

        totalDistanceTravelled = 0f;

        unitPositionHistory.Enqueue(transform.position);

        if (unitPositionHistory == null || unitPositionHistory.Count <= positionSampleCount) return;

        Vector3 oldPosition = unitPositionHistory.Dequeue();
        totalDistanceTravelled = (oldPosition - transform.position).sqrMagnitude;

        isStuck = (totalDistanceTravelled < minMovementToAvoidDoom * minMovementToAvoidDoom
                  && (HordeManager.Instance.GetPlayerController().transform.position - transform.position).sqrMagnitude > (attackRange + 1f) * (attackRange + 1f))
                  ? true : false;
    }


    private float doomTimer = 0f;
    private void StuckUnitHandler()
    {
        if (!isStuck)
        {
            doomTimer = 0f;
            return;
        }

        doomTimer += Time.deltaTime;
        if (doomTimer < HordeManager.Instance.doomTime) return;
        doomTimer = 0f;

        Death(false);
    }
}
