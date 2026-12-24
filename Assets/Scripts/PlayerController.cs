using UnityEngine;
using System;
using Unity.VisualScripting;

//Player Rotates normally when walking but the rotation is overridden by the shooting button;
public class PlayerController : MonoBehaviour, IDamageable
{
    #region Event
    public event Action OnHealthChanged;
    #endregion


    [Header("Reference")]
    private CharacterController playerController;

    [Header("Settings")]
    private Vector3 movementDirection;
    private Vector3 shootDirection;

    [SerializeField] private float moveSpeed;



    private void OnEnable()
    {
        CurrentHealth = fullHealth;
    }


    private void Start()
    {
        playerController = GetComponent<CharacterController>();
    }


    private void Update()
    {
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
        if (movementDirection.sqrMagnitude < 0.02f) return;

        playerController.Move(movementDirection * Time.deltaTime * moveSpeed);
    }

    private void RotationHandler_NormalMovement()
    {
        if (movementDirection.sqrMagnitude < 0.02f || shootDirection.sqrMagnitude >= 0.02f) return;

        Quaternion normalTargetRotation = Quaternion.LookRotation(movementDirection);
        transform.rotation = normalTargetRotation;
    }

    private void RotationHandler_Shooting()
    {
        if (InputManager.Instance.GetShootDirection().sqrMagnitude < 0.02f) return;

        Quaternion overriddenTargetRotation = Quaternion.LookRotation(shootDirection);
        transform.rotation = overriddenTargetRotation;  
    }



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
    public float GetFullHealth()
    {
        return fullHealth;
    }
}

