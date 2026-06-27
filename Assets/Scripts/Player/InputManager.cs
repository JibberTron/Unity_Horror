using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public Vector2 moveDirection { get; private set; } = Vector2.zero;
    public Vector2 lookDirection { get; private set; } = Vector2.zero;
    public bool invertMouseY = true;
    
    PlayerInputs input = null;
    bool moveIsPressed;

    public bool MoveIsPressed => moveIsPressed;
    
     void OnEnable()
    {
        input = new PlayerInputs();
        input.Enable();
        input.Player.Move.performed += SetMove;
        input.Player.Move.canceled += SetMove;

        input.Player.Look.performed += SetLook;
        input.Player.Look.canceled += SetLook;
    }
    void OnDisable()
    {
        input.Player.Move.performed -= SetMove;
        input.Player.Move.canceled -= SetMove;

        input.Player.Look.performed -= SetLook;
        input.Player.Look.canceled -= SetLook;
        input.Disable();
    }
    void SetMove(InputAction.CallbackContext ctx)
    {
        moveDirection = ctx.ReadValue<Vector2>();
        moveIsPressed = !(moveDirection == Vector2.zero);
    }
    void SetLook(InputAction.CallbackContext ctx)
    {
        lookDirection = ctx.ReadValue<Vector2>();
    }
}
