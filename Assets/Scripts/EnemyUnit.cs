using System;
using UnityEngine;

public class EnemyUnit : MonoBehaviour, IDamageable
{
    #region Events
    public event Action<EnemyUnit> OnUnitDead;
    public event Action<float> OnHealthChanged;
    #endregion

    [Header("Reference")]
    private HordeFormation hordeFormation;
    private Vector3 targetPosition;
    private CapsuleCollider unitCollider;

    [Header("Settings")]
    private float unitHealth;
    private float moveSpeed = 3f;

    private float randomSpeedCalculationCooldownTime = 3f; //Once every 3 seconds;
    private float randomSpeedCalculationElapsedTime = 3f;


    /* BASIC PLAN FOR UPGRADE:
     * Enemy Unit overrides it's position based on which type of unit it is.
     * If it's a meele combatant or bomber then it'll just fight normally but,
     * if it's a gun man or grenader then it'll stay far and act accordingly;
     */



    public void InitializeUnit(HordeFormation hordeFormation, float unitHealth, float moveSpeed)
    {
        this.hordeFormation = hordeFormation;
        this.unitHealth = unitHealth;
        this.moveSpeed = moveSpeed;
    }

    public void UpdatePosition(Vector3 targetPosition)
    {
        this.targetPosition = targetPosition;
    }



    private void Awake()
    {
        unitCollider = GetComponent<CapsuleCollider>();
    }

    private void Start()
    {
        SetRandomSpeed();
    }


    private void Update()
    {
        Fight();
        IndependentMovementHandler();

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
    private float rangedDamage = 5f;

    private float hitRate = 2f;//How many times does it hit per second;
    private float hitElapsedTime = 0f;
    private void Fight()
    {
        if (IsARangedUnit())
        {
            Vector3 dirToPlayer = (HordeManager.Instance.GetPlayerController().transform.position - transform.position).normalized;
            Physics.Raycast(transform.position, dirToPlayer, rangedUnitRange);
        }
        else
        {
            hitElapsedTime += Time.deltaTime;
            if (hitElapsedTime < 1 / hitRate) return;
            hitElapsedTime = 0f;

            Collider[] colliders = Physics.OverlapSphere(transform.position, normalUnitRange, HordeManager.Instance.enemyLayer);
            if (colliders.Length == 0) return;

            foreach (Collider collider in colliders)
            {
                if (collider.TryGetComponent<IDamageable>(out IDamageable iDamageable)) iDamageable.TakeDamage(damageAmount);
            }
        }
    }
    private float fireElapsedTime = 0f;
    private void Fire(Vector3 direction, float rate)
    {
        fireElapsedTime += Time.deltaTime;
        if (fireElapsedTime < 1 / rate) return;
        fireElapsedTime = 0f;

        if (Physics.Raycast(transform.position, direction,out RaycastHit hit, rangedDistance, HordeManager.Instance.enemyLayer))
        {
            PlayerController playerController;
            if (hit.collider.TryGetComponent<PlayerController>(out playerController))
            {
                playerController.TakeDamage(rangedDamage);
            }
        }
    }

    /*private void Fight()
    {
        hitElapsedTime += Time.deltaTime;
        if (hitElapsedTime < 1 / hitRate) return;
        hitElapsedTime = 0f;

        Collider[] colliders = Physics.OverlapSphere(transform.position, attackRange, HordeManager.Instance.enemyLayer);
        if (colliders.Length == 0) return;

        foreach (Collider collider in colliders)
        {
            if (collider.TryGetComponent<IDamageable>(out IDamageable iDamageable)) iDamageable.TakeDamage(damageAmount);
        }
    }*/


    #region UnitMovement
    private bool freezeMovement = false;
    private void UnitMovementHandler()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * moveSpeed);
    }


    private bool canMove;
    private float radius = 0.5f; //Radius of the capsule cast;
    private float castDistance = 0.5f; //Capsule cast distance;

    //Timer to kill that troop automatically;
    [Tooltip("Doom Time is the time in which the object dies")]
    [SerializeField] private float doomTime = 10f;
    [SerializeField] private float doomTimer = 0f;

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

    /*private void IndependentMovementHandler()
    {
        if (freezeMovement) //Freeze Movement;
        {
            if(knockbackDirection != Vector3.zero) ApplyKnockbackForce();

            elapsedFreezeTime += Time.deltaTime;
            if (elapsedFreezeTime < freezeTime) return;
            elapsedFreezeTime = 0f;
            freezeMovement = false;
        }
        
        Vector3 moveDirection = (targetPosition - transform.position).normalized;
        Vector3 p1 = transform.position + Vector3.up * +0.5f;
        Vector3 p2 = transform.position + Vector3.up * -0.5f;

        canMove = !Physics.CapsuleCast(p1, p2, radius, moveDirection, out RaycastHit hit, castDistance);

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
            && !Physics.CapsuleCast(p1, p2, radius - 0.2f, rightToNormal, castDistance))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + rightToNormal, Time.deltaTime * moveSpeed);
                doomTimer = 0f;
            }

            //Check Left;
            else if (Vector3.Dot(leftToNormal, moveDirection) >= 0f
            && !Physics.CapsuleCast(p1, p2, radius - 0.2f, leftToNormal, castDistance))
            {
                transform.position = Vector3.MoveTowards(transform.position, transform.position + leftToNormal, Time.deltaTime * moveSpeed);
                doomTimer = 0f;
            }
            //Testing;
            else
            {
                doomTimer += Time.deltaTime;
                if (doomTimer < doomTime) return;
                hordeFormation.RemoveUnit(this);
            }
        }
    }*/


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
        unitHealth -= damageAmount;

        OnHealthChanged?.Invoke(unitHealth); //Subscribed by HealthBar
        if (unitHealth <= 0)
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
        return unitHealth;
    }
}
