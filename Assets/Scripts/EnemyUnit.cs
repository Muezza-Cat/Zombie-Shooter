using System;
using UnityEngine;

public class EnemyUnit : MonoBehaviour, IDamageable
{
    #region Events
    public event Action<EnemyUnit> OnUnitDead;
    public event Action OnHealthChanged;
    #endregion

    [Header("Reference")]
    private HordeFormation hordeFormation;
    private Vector3 targetPosition;
    private CapsuleCollider unitCollider;
    private ParticleSystem bulletParticleSystem;

    [Header("Settings")]
    private float fullHealth;
    private float currentHealth;
    private float moveSpeed = 3f;

    private float randomSpeedCalculationCooldownTime = 3f; //Once every 3 seconds;
    private float randomSpeedCalculationElapsedTime = 3f;


    /* BASIC PLAN FOR UPGRADE:
     * Enemy Unit overrides it's position based on which type of unit it is.
     * If it's a meele combatant or bomber then it'll just fight normally but,
     * if it's a gun man or grenader then it'll stay far and act accordingly;
     */



    public void InitializeUnit(HordeFormation hordeFormation, float fullHealth, float moveSpeed)
    {
        this.hordeFormation = hordeFormation;
        this.fullHealth = fullHealth;
        this.moveSpeed = moveSpeed;

        currentHealth = fullHealth;
    }

    public void UpdatePosition(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }



    private void Awake()
    {
        unitCollider = GetComponent<CapsuleCollider>();
        bulletParticleSystem = GetComponentInChildren<ParticleSystem>();
    }

    private void Start()
    {
        SetRandomSpeed();
    }


    private void Update()
    {
        Attack();
        IndependentMovementHandler();
        IndependentRotationHandler();

        randomSpeedCalculationElapsedTime += Time.deltaTime;
        if (randomSpeedCalculationElapsedTime < randomSpeedCalculationCooldownTime) 
        {
            randomSpeedCalculationElapsedTime = 0f;
            SetRandomSpeed();
        }
    }


    //Testing;
    private float normalUnitRange = 2f;
    private float rangedUnitRange = 11f;

    private float damageAmount = 2f;

    private float attackElapsedTime = 0f;
    private float attackRate = 1f;

    //Needs modification;
    private void Attack()
    {
        attackElapsedTime += Time.deltaTime;
        if (attackElapsedTime < 1f / attackRate) return;
        attackElapsedTime = 0f;

        switch (hordeFormation.hordeController.poolKey)
        {
            default:
            case ObjectPooler.PoolKey.UnitType_1:
                //Let unit type 1 is swords man.
                MeleeCombat();
                break;
            case ObjectPooler.PoolKey.UnitType_2:
                //Let unit type 2 is gun man.
                Fire();
                break;
            case ObjectPooler.PoolKey.UnitType_3:
                //Let unit type 3 is gun man too;
                Fire();
                break;
        }
    }


    private void MeleeCombat()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, normalUnitRange, HordeManager.Instance.enemyLayer);
        if (colliders.Length == 0) return;

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable iDamageable)) iDamageable.TakeDamage(damageAmount);
        }
    }
    private void Fire()
    {
        Vector3 dirToPlayer = HordeManager.Instance.GetPreviousPlayerPosition() - transform.position;
        float sqrDstToPlayer = dirToPlayer.sqrMagnitude;

        if (sqrDstToPlayer > rangedUnitRange * rangedUnitRange) return;
        
        if (bulletParticleSystem != null) bulletParticleSystem.Emit(1);
        //Improvement Proposal : use coroutines for delayed damage or checking to ensure precise sync between the particle hit and damage;
        //Randomize hit time for all units, player gets one shotted if is in the range and doesn't move;
        if (Physics.Raycast(transform.position, dirToPlayer, out RaycastHit hit, rangedUnitRange, HordeManager.Instance.enemyLayer))
        {
            Debug.Log(hit.collider.name);
            if (hit.collider.TryGetComponent<IDamageable>(out IDamageable iDamageable))
            {
                Debug.Log("Hitting the player");
                iDamageable.TakeDamage(damageAmount);
            }
        }
    }



    #region UnitMovement
    private bool freezeMovement = false;

    private bool canMove;
    private float radius = 0.5f; //Radius of the capsule cast;
    private float castDistance = 0.5f; //Capsule cast distance;

    //Timer to kill that troop automatically;
    [Tooltip("Doom Time is the time in which the object dies")]
    [SerializeField] private float doomTime = 10f;
    [SerializeField] private float doomTimer = 0f;

    private Vector3 lookDir;
    private float freezeTime = 1f;
    private float elapsedFreezeTime = 0f;
    private float rangedDistance = 10f;
    private void IndependentMovementHandler()
    {
        if (freezeMovement) //Freeze Movement;
        {
            if(knockbackDirection != Vector3.zero) ApplyKnockbackForce();

            elapsedFreezeTime += Time.deltaTime;
            if (elapsedFreezeTime < freezeTime) return;
            elapsedFreezeTime = 0f;
            freezeMovement = false;
        }

        /* BASIC MODEL
         * if(unit type is ranged) Move towards the controller but if player is nearby just keep distance.
         * else just move with the controller;
         */

        //Needs modification, ranged enemies in difficulty medium too;
        if (!IsARangedUnit())
        {
            Move();
        }
        else
        {
            float distanceToPlayer = (HordeManager.Instance.GetPlayerController().transform.position - transform.position).sqrMagnitude;
            if (distanceToPlayer <= rangedDistance * rangedDistance) NoMove();
            else Move();
        }
    }
    private void IndependentRotationHandler()
    {
        Vector3 dirToTargetPos = targetPosition - transform.position;
        Vector3 dirToPlayer = HordeManager.Instance.GetPreviousPlayerPosition() - transform.position;
        lookDir = (dirToPlayer.sqrMagnitude <= rangedUnitRange * rangedUnitRange)? dirToPlayer : dirToTargetPos;

        lookDir.y = 0f;

        if (lookDir.sqrMagnitude > 0.001f)
        {
            Quaternion lookRot = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(lookDir), 360f * Time.deltaTime);
            transform.rotation = lookRot;
        }
    }


    //Testing;
    private bool IsARangedUnit()
    {
        bool isARangedUnit = false;
        foreach (ObjectPooler.PoolKey poolKey in HordeManager.Instance.GetRangedUnitPoolKeys())
        {
            if (hordeFormation.hordeController.poolKey == poolKey) isARangedUnit = true;
        }

        return isARangedUnit;
    }

    private void Move()
    {
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        Vector3 p1 = transform.position + Vector3.up * +0.5f;
        Vector3 p2 = transform.position + Vector3.up * -0.5f;

        canMove = !Physics.CapsuleCast(p1, p2, radius, moveDirection, out RaycastHit hit, castDistance, hordeFormation.hordeController.GetInteractableLayers());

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
            if (Vector3.Dot(rightToNormal, moveDirection) >= 0f
            && !Physics.CapsuleCast(p1, p2, radius - 0.2f, rightToNormal, castDistance, hordeFormation.hordeController.GetInteractableLayers()))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + rightToNormal, Time.deltaTime * moveSpeed);
                doomTimer = 0f;
            }

            //Check Left;
            else if (Vector3.Dot(leftToNormal, moveDirection) >= 0f
            && !Physics.CapsuleCast(p1, p2, radius - 0.2f, leftToNormal, castDistance, hordeFormation.hordeController.GetInteractableLayers()))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + leftToNormal, Time.deltaTime * moveSpeed);
                doomTimer = 0f;
            }
        }
    }
    private void NoMove()
    {
        //No Movement, just rotation and fire at player;
    }

    

    private Vector3 knockbackDirection = Vector3.zero;
    private Vector3 endPosition;
    private void ApplyKnockbackForce()
    {
        transform.position = Vector3.MoveTowards(transform.position, endPosition, Time.deltaTime * 5f);
    }

    public void FreezeUnitMovement(float freezeTime, Vector3 knockbackDirection, Vector3 explosivePosition, float explosionRange)
    {
        this.knockbackDirection = knockbackDirection;
        endPosition = transform.position + knockbackDirection * (explosionRange - (transform.position - explosivePosition).magnitude);
        freezeMovement = true;
        this.freezeTime = freezeTime;
    }
    #endregion

    #region UnitSpeedHandler
    [Header("Speed Settings")]
    [SerializeField] private float crestSpeed = 4.5f;
    [SerializeField] private float troughSpeed = 6.5f;
    private void SetRandomSpeed()
    {
        moveSpeed = UnityEngine.Random.Range(troughSpeed, crestSpeed);
    }
    #endregion

    #region OverriddenMethods
    public void TakeDamage(float damageAmount)
    {
        currentHealth -= damageAmount;

        OnHealthChanged?.Invoke(); //Subscribed by HealthBar
        if (currentHealth <= 0)
        {
            OnUnitDead?.Invoke(this); //Subscribed by the HordeFormation
            hordeFormation.units.Remove(this);
        }
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }
    #endregion


    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    public float GetFullHealth()
    {
        return fullHealth;
    }
}
