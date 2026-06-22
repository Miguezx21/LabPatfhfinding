using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class FPSMovement : MonoBehaviour
{
    [Header("Velocidad")]
    public float walkSpeed = 6f;
    public float sprintSpeed = 10f;
    public float groundDrag = 6f;
    public float airDrag = 1f;

    [Header("Salto")]
    public float jumpForce = 6f;
    public int maxJumps = 1;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask groundMask;

    [Header("Aire")]
    [Range(0f, 1f)]
    public float airControl = 0.4f;

    private Rigidbody rb;
    private Animator  animator;
    private Transform cameraTransform;
    private bool isGrounded;
    private int jumpsLeft;

    void Start()
    {
        rb       = GetComponent<Rigidbody>();
        animator = GetComponent<Animator>();
        rb.freezeRotation = true;
        rb.interpolation  = RigidbodyInterpolation.Interpolate;

        if (Camera.main != null)
            cameraTransform = Camera.main.transform;

        if (groundMask == 0)
            groundMask = ~0;

        jumpsLeft = maxJumps;
    }

    void Update()
    {
        CheckGround();
        HandleJump();
        ApplyDrag();
        LimitSpeed();
        UpdateAnimator();
    }

    void UpdateAnimator()
    {
        if (animator == null) return;
        float flatSpeed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
        animator.SetFloat("Speed", flatSpeed);
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void CheckGround()
    {
        bool wasGrounded = isGrounded;
        isGrounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.25f, groundMask);

        if (isGrounded && !wasGrounded)
            jumpsLeft = maxJumps;
    }

    void MovePlayer()
    {
        var kb = Keyboard.current;
        float h = 0f;
        float v = 0f;

        if (kb != null)
        {
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) h += 1f;
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) h -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed)   v += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) v -= 1f;
        }

        Vector3 forward = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
            : transform.forward;
        Vector3 right = cameraTransform != null
            ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
            : transform.right;

        Vector3 dir = (forward * v + right * h).normalized;
        bool sprinting = kb != null && kb.leftShiftKey.isPressed;
        float speed = sprinting ? sprintSpeed : walkSpeed;

        float control = isGrounded ? 1f : airControl;
        rb.AddForce(dir * speed * 10f * control, ForceMode.Force);
    }

    void HandleJump()
    {
        var kb = Keyboard.current;
        if (kb != null && kb.spaceKey.wasPressedThisFrame && jumpsLeft > 0)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            jumpsLeft--;
        }
    }

    void ApplyDrag()
    {
        rb.linearDamping = isGrounded ? groundDrag : airDrag;
    }

    void LimitSpeed()
    {
        bool sprinting = Keyboard.current != null && Keyboard.current.leftShiftKey.isPressed;
        float maxSpeed = sprinting ? sprintSpeed : walkSpeed;

        Vector3 flat = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flat.magnitude > maxSpeed)
        {
            Vector3 capped = flat.normalized * maxSpeed;
            rb.linearVelocity = new Vector3(capped.x, rb.linearVelocity.y, capped.z);
        }
    }
}
