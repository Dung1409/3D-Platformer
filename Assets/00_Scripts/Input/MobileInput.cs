using UnityEngine;
using UnityEngine.UI;
public class MobileInput : MonoBehaviour, IInputProvider
{
    private Joystick joystick => Joystick.Instance;
    [SerializeField] private Button jumpButton;

    bool isJumpPressed = false;

    void Awake()
    {
        if (!Application.isMobilePlatform)
        {
            DisableHandle();
        }
        jumpButton.onClick.AddListener(OnJumpButtonPressed);
        SubcribeListener();
    }

    private void OnJumpButtonPressed()
    {
        isJumpPressed = true;
    }

    public Vector2 MoveInput => joystick.inputVector;

    public bool Jump => isJumpPressed;

    void LateUpdate()
    {
        isJumpPressed = false;
    }


    void DisableHandle()
    {
        Joystick.Instance.gameObject.SetActive(false);
        jumpButton.gameObject.SetActive(false);
    }

    public void SubcribeListener()
    {
        Observer.Subscribe("MobileInput", (data) =>
        {
            PlayerController player = data[0] as PlayerController;
            Init(player);
        });
    }

    public void Init(PlayerController player)
    {
        player.Input = this;
    }

    void OnDisable()
    {
        Observer.Unsubscribe("MobileInput", (data) =>
        {
            PlayerController player = data[0] as PlayerController;
            Init(player);
        });
    }
}