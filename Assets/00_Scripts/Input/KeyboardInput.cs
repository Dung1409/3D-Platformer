using UnityEngine;
using UnityEngine.InputSystem;
public class KeyboardInput : MonoBehaviour, IInputProvider
{
    InputAction moveAction;
    InputAction jumpAction;
    public bool Jump => jumpAction.triggered;

    public Vector2 MoveInput => moveAction.ReadValue<Vector2>();

    void Awake()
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

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        moveAction.Enable();
        jumpAction.Enable();

        SubcribeListener();
    }

    void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        Observer.Unsubscribe("KeyboardInput", (data) =>
        {
            PlayerController player = data[0] as PlayerController;
            Init(player);
        });
    }

    public void SubcribeListener()
    {
        Observer.Subscribe("KeyboardInput", (data) =>
        {
            PlayerController player = data[0] as PlayerController;
            Init(player);
        });
    }

    public void Init(PlayerController player)
    {
        player.Input = this;
    }

}