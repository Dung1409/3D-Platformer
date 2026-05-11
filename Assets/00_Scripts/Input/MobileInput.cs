using UnityEngine;
using UnityEngine.UI;

public class MobileInput : MonoBehaviour, IInputProvider
{
    private Joystick joystick => Joystick.Instance;
    [SerializeField] private Button jumpButton;

    private bool isJumpPressed;

    public Vector2 MoveInput => joystick.inputVector;

    public bool Jump => isJumpPressed;

    private void Awake()
    {

        jumpButton.onClick.AddListener(OnJumpPressed);
    }

    void OnJumpPressed()
    {
        isJumpPressed = true;
    }

    private void LateUpdate()
    {
        isJumpPressed = false;
    }

    public void Active()
    {
        joystick.gameObject.SetActive(true);
        jumpButton.gameObject.SetActive(true);
    }

    public void Deactive()
    {
        joystick.gameObject.SetActive(false);
        jumpButton.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        jumpButton.onClick.RemoveListener(OnJumpPressed);
    }
}