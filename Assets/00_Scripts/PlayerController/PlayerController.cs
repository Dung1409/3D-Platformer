using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(PlayerAnimationController))]
public class PlayerController : MonoBehaviour
{
    Rigidbody rb;
    PlayerAnimationController anim;
    [Header("Movement")]
    [SerializeField] float speed = 5f;
    [SerializeField] float jumpForce = 10f;

    [Header("Ground Check")]
    [SerializeField] float groundCheckDistance = 0.1f;
    [SerializeField] LayerMask groundLayer;


    public IInputProvider Input { get; set; }

    public PlayerStateMachine stateMachine { get; private set; }

    Vector3 GroundOrigin =>
        transform.position + Vector3.up * 0.1f;

    void Awake()
    {
        rb = gameObject.GetOrAddComponent<Rigidbody>();
        anim = gameObject.GetOrAddComponent<PlayerAnimationController>();
        stateMachine = new PlayerStateMachine(this);
        rb.constraints = RigidbodyConstraints.FreezeRotation;
    }

    void Start()
    {
        ChoosePlatform();
        groundLayer = LayerMask.GetMask("Ground");
    }

    void Update()
    {
        Debug.Log(Input.MoveInput);
        Debug.Log(stateMachine.Machine.currentState);
        stateMachine.Update();
    }

    void FixedUpdate()
    {
        stateMachine.FixedUpdate();
    }

    #region Movement

    public void Move()
    {
        Vector2 input = Input.MoveInput;

        Rotate(input);

        Vector3 velocity = new(
            input.x * speed,
            rb.linearVelocity.y,
            input.y * speed
        );
        rb.linearVelocity = velocity;
    }
    public void Jump()
    {
        Vector2 input = Input.MoveInput;

        Vector3 direction =
            new(input.x, 0f, input.y);

        Vector3 force =
            Vector3.up * jumpForce +
            direction;

        rb.AddForce(force, ForceMode.Impulse);
    }

    void Rotate(Vector2 input)
    {
        Vector3 direction = new(input.x, 0, input.y);
        transform.RotateToward(direction, 10f);
    }

    #endregion

    #region State Machine
    public void ChangeAnimation(PlayerState state)
    {
        anim.SetState(state);
    }

    public void PlayerDie()
    {
        anim.PlayDie();
    }

    public float VerticalVelocity
    => rb.linearVelocity.y;

    #endregion

    #region Ground Check

    public bool IsGrounded()
    {
        return PhysicsUtility.IsGrounded(
            transform,
            groundCheckDistance,
            groundLayer
        );
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawLine(
            GroundOrigin,
            GroundOrigin + Vector3.down * groundCheckDistance
        );
    }

    #endregion

    #region Collision

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("DeadZone"))
        {
            stateMachine.ChangeState<DieState>();
        }
    }

    #endregion

    void ChoosePlatform()
    {
        string platform =
            Application.isMobilePlatform
            ? "MobileInput"
            : "KeyboardInput";

        Observer.Notify(
            platform,
            new object[] { this }
        );
    }

    public void Die()
    {
        anim.PlayDie();
    }
}

public enum PlayerState
{
    Idle,
    Move,
    Jump,
}