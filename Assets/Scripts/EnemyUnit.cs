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
        //UnitMovementHandler();
        IndependentMovementHandler();

        randomSpeedCalculationElapsedTime += Time.deltaTime;
        if (randomSpeedCalculationElapsedTime < randomSpeedCalculationCooldownTime) 
        {
            randomSpeedCalculationElapsedTime = 0f;
            SetRandomSpeed();
        }
    }


    private void Fight()
    {

    }


    #region UnitMovement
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
    private void IndependentMovementHandler()
    {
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
            /*else
            {
                doomTimer += Time.deltaTime;
                if (doomTimer < doomTime) return;
                hordeFormation.RemoveUnit(this);
            }*/
        }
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
    #endregion


    public float GetCurrentHealth()
    {
        return unitHealth;
    }
}
