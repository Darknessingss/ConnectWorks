using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(-100)]
public class PlayerMovementController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 4f;
    [SerializeField] private float runSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float minJumpDistance = 0.01f;
    [SerializeField] private float maxJumpDistance = 0.65f;
    [SerializeField] private LayerMask groundMask;

    [Header("Animator")]
    [SerializeField] private Animator animator;

    [SerializeField] private Rigidbody rigidbodyComponent;
    [SerializeField] private Transform movementCamera;
    [SerializeField] private CinemachineOrbitalFollow orbit;
    [SerializeField] private float mouseSensitivity = 0.14f;
    [SerializeField] private float stickSpeed = 130f;
    private InputAction move, sprint, jump, look;
    public bool InputBlocked { get; set; }
    private Vector2 moveInput;
    private bool isSprinting;
    private bool isGrounded;
    private bool jumpPressed;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int JumpHash = Animator.StringToHash("Jump");
    private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");

    void Awake()
    {
        var player = InputSystem.actions.FindActionMap("Player", true);
        move = player.FindAction("Move", true);
        sprint = player.FindAction("Sprint", true);
        jump = player.FindAction("Jump", true);
        look = player.FindAction("Look", true);
    }

    private void Update()
    {
        if (!InputBlocked && Time.timeScale > 0 && jump.WasPressedThisFrame())
            jumpPressed = true;
    }

    private void LateUpdate()
    {
        if (!orbit || InputBlocked || Time.timeScale <= 0 || !Application.isFocused) return;

        bool stick = look.activeControl?.device is Gamepad;
        Vector2 delta = look.ReadValue<Vector2>() *
            (stick ? stickSpeed * Time.deltaTime : mouseSensitivity * AudioSettingsController.LookSensitivity);
        orbit.HorizontalAxis.Value = orbit.HorizontalAxis.ClampValue(orbit.HorizontalAxis.Value + delta.x);
        orbit.VerticalAxis.Value = orbit.VerticalAxis.ClampValue(orbit.VerticalAxis.Value - delta.y);
    }

    void FixedUpdate()
    {
        moveInput = InputBlocked ? Vector2.zero : move.ReadValue<Vector2>();
        isSprinting = !InputBlocked && sprint.IsPressed();
        if (InputBlocked) jumpPressed = false;
        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, out RaycastHit hit, maxJumpDistance, groundMask)
                     && hit.distance >= minJumpDistance;

        bool isMoving = moveInput.sqrMagnitude > 0.01f;
        float targetSpeed = 0f;
        float animationSpeed = 0f;
        Vector3 moveDirection = Vector3.zero;

        if (isMoving)
        {
            Vector3 forward = movementCamera != null
                ? Vector3.ProjectOnPlane(movementCamera.forward, Vector3.up).normalized
                : Vector3.forward;
            Vector3 right = Vector3.Cross(Vector3.up, forward);
            moveDirection = (right * moveInput.x + forward * moveInput.y).normalized;
            targetSpeed = isSprinting ? runSpeed : walkSpeed;
            animationSpeed = targetSpeed / runSpeed;

            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            rigidbodyComponent.MoveRotation(Quaternion.Slerp(rigidbodyComponent.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime));
        }

        Vector3 currentVelocity = rigidbodyComponent.linearVelocity;
        currentVelocity.x = moveDirection.x * targetSpeed;
        currentVelocity.z = moveDirection.z * targetSpeed;
        rigidbodyComponent.linearVelocity = currentVelocity;

        animator.SetFloat(SpeedHash, animationSpeed, 0.1f, Time.fixedDeltaTime);
        animator.SetBool(IsGroundedHash, isGrounded);

        if (jumpPressed && isGrounded)
        {
            rigidbodyComponent.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            animator.SetTrigger(JumpHash);
        }
        jumpPressed = false;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.red;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * maxJumpDistance);

        Gizmos.color = Color.green;
        Gizmos.DrawRay(groundCheck.position, Vector3.down * minJumpDistance);
    }
}