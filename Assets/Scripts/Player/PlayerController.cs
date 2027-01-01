using UnityEngine;
using System;

//Player Rotates normally when walking but the rotation is overridden by the shooting button;
public class PlayerController : MonoBehaviour, IDamageable
{
    #region Event
    public event Action OnHealthChanged;
    #endregion

    #region Fields
    [Header("Reference")]
    private CharacterController playerController;
    [SerializeField] private Transform playerSpawnPoint;

    [Header("Settings")]
    private Vector3 movementDirection;
    private Vector3 shootDirection;

    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float rotSpeed = 50f;
    #endregion



    private void Awake()
    {
        playerController = GetComponent<CharacterController>();

        CurrentHealth = fullHealth;
    }

    private void Update()
    {
        if (GameManager.Instance.gameState != GameManager.GameState.GamePlaying) return;

        if (InputManager.Instance == null)
        {
            Debug.LogError("InputManager has Failed");
            return;
        }

        InputReader();

        MovementHandler();
        RotationHandler_NormalMovement();
        RotationHandler_Shooting();
    }


    private void InputReader()
    {
        movementDirection = new Vector3(InputManager.Instance.GetMoveDirection().x, 0f, InputManager.Instance.GetMoveDirection().y);
        shootDirection = new Vector3(InputManager.Instance.GetShootDirection().x, 0f, InputManager.Instance.GetShootDirection().y);
    }

    private void MovementHandler()
    {
        if (freezeMovement)
        {
            if (knockbackDirection != Vector3.zero) ApplyKnockbackForce();

            elapsedFreezeTime += Time.deltaTime;
            if (elapsedFreezeTime < freezeTime) return;
            elapsedFreezeTime = 0f;

            freezeMovement = false;
        }

        if (movementDirection.sqrMagnitude < 0.02f) return;

        playerController.Move(movementDirection * Time.deltaTime * moveSpeed);
    }

    private void RotationHandler_NormalMovement()
    {
        if (movementDirection.sqrMagnitude < 0.02f || shootDirection.sqrMagnitude >= 0.02f) return;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(movementDirection, Vector3.up), Time.deltaTime * rotSpeed);
    }
    /*private void RotationHandler_NormalMovement()
    {
        if (movementDirection.sqrMagnitude < 0.02f || shootDirection.sqrMagnitude >= 0.02f) return;

        Quaternion normalTargetRotation = Quaternion.LookRotation(movementDirection);
        transform.rotation = normalTargetRotation;
    }*/

    private void RotationHandler_Shooting()
    {
        if (InputManager.Instance.GetShootDirection().sqrMagnitude < 0.02f) return;

        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(shootDirection), Time.deltaTime * rotSpeed);  
    }
    /*private void RotationHandler_Shooting()
    {
        if (InputManager.Instance.GetShootDirection().sqrMagnitude < 0.02f) return;

        Quaternion overriddenTargetRotation = Quaternion.LookRotation(shootDirection);
        transform.rotation = overriddenTargetRotation;  
    }
*/


    //Health System;
    [SerializeField] private float fullHealth = 100f;

    private float currentHealth;
    public float CurrentHealth
    {
        get
        {
            return currentHealth;
        }
        private set
        {
            currentHealth = (value <= 0f) ? 0f : (value >= fullHealth)? fullHealth : value;

            if (value <= 0f)
            {
                Death();
            }
        }
    }

    private void Death()
    {
        this.gameObject.SetActive(false);
    }
    public void TakeDamage(float damageAmount)
    {
        if (damageAmount <= 0) return;

        CurrentHealth -= damageAmount;
        OnHealthChanged?.Invoke();
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }
    public bool IsActive()
    {
        return this.gameObject.activeSelf;
    }
    public float GetFullHealth()
    {
        return fullHealth;
    }


    [Header("Knockback Settings")]
    protected Vector3 knockbackDirection = Vector3.zero;
    protected Vector3 endPosition;
    private bool freezeMovement;
    private float freezeTime;
    private float elapsedFreezeTime = 0f;
    public void FreezeUnitMovement(float freezeTime, Vector3 knockbackDirection, Vector3 explosivePosition, float explosionRange)
    {
        this.knockbackDirection = knockbackDirection;
        endPosition = transform.position + knockbackDirection * (explosionRange - (transform.position - explosivePosition).magnitude);

        freezeMovement = true;
        this.freezeTime = freezeTime;
    }
    public void ApplyKnockbackForce()
    {
        transform.position = Vector3.MoveTowards(transform.position, endPosition, Time.deltaTime * 5f);
    }




    public void ResetData()
    {
        CurrentHealth = fullHealth;
    }
}

