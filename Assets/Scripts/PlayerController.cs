using UnityEngine;


//Player Rotates normally when walking but the rotation is overridden by the shooting button;
public class PlayerController : MonoBehaviour, IDamageable
{
    private CharacterController playerController;

    [Header("Settings")]
    private Vector3 movementDirection;
    private Vector3 shootDirection;

    [SerializeField] private float moveSpeed;



    private void Start()
    {
        playerController = GetComponent<CharacterController>();
        PrintName();
    }


    private void PrintName()
    {
        Debug.Log("My Name Is Copilot");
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



    //Under Construction;
    public void TakeDamage(float damageAmount)
    {
    }
}

