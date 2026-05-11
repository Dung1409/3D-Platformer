using UnityEngine;
using UnityEngine.InputSystem;

public class KeyboardInput : MonoBehaviour, IInputProvider
{
    private InputAction moveAction;
    private InputAction jumpAction;

    public Vector2 MoveInput => moveAction.ReadValue<Vector2>();

    public bool Jump => jumpAction.triggered;

    private void Awake()
    {
        moveAction = new InputAction("Move", InputActionType.Value);

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");

        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");

        jumpAction = new InputAction(
            "Jump",
            InputActionType.Button,
            "<Keyboard>/space"
        );
    }

    public void Active()
    {
        moveAction.Enable();
        jumpAction.Enable();
    }

    public void Deactive()
    {
        // moveAction.Disable();
        // jumpAction.Disable();
    }

    private void OnDestroy()
    {
        moveAction.Dispose();
        jumpAction.Dispose();
    }
}