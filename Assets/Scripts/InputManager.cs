using UnityEngine;



public class InputManager : MonoBehaviour
{
    #region Singleton
    public static InputManager Instance { get; private set; }
    #endregion


    //Script
    private CustomInputSystem inputSystem;

    //Input
    private Vector2 moveDirection;
    private Vector2 shootDirection; //testing



    private void Awake()
    {
        Instance = this;

        inputSystem = new CustomInputSystem();
        inputSystem.Enable();

        if (inputSystem == null) Debug.Log("InputSystem is null");
    }


    private void Update()
    {
        moveDirection = inputSystem.Touch.Move.ReadValue<Vector2>();
        shootDirection = inputSystem.Touch.Shoot.ReadValue<Vector2>(); //Testing;
    }


    public Vector2 GetMoveDirection()
    {
        return moveDirection.normalized;
    }

    public Vector2 GetShootDirection()
    {
        return shootDirection; //Not NORMALIZED because normalized value makes the sqr magnitude to be either 0 or 1f and won't keep the value in the middle;
    }
}
