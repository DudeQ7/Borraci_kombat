using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour, IRoundListener
{
    private const string GroundTag = "Ground";

    [SerializeField] private Rigidbody rb;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference punchAction;
    [SerializeField] private InputActionReference jumpAction;
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 10f;
    [SerializeField] private float fallAcceleration = 10f;

    private float moveInput;
    private int groundContacts;
    private bool jumpRequested;
    private bool controlEnabled = true;
    private Vector3 spawnPosition;
    private Quaternion spawnRotation;

    private bool IsGrounded => groundContacts > 0;

    private void Awake()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        spawnPosition = transform.position;
        spawnRotation = transform.rotation;
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        punchAction.action.Enable();
        jumpAction.action.Enable();
    }

    private void OnDisable()
    {
        moveAction.action.Disable();
        punchAction.action.Disable();
        jumpAction.action.Disable();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(GroundTag))
        {
            groundContacts++;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag(GroundTag) && groundContacts > 0)
        {
            groundContacts--;
        }
    }

    private void Update()
    {
        // No input once the round is over, and none while the game is paused (timeScale 0).
        if (!controlEnabled || Time.timeScale <= 0f)
        {
            moveInput = 0f;
            jumpRequested = false;
            return;
        }

        moveInput = moveAction.action.ReadValue<float>();
        if (jumpAction.action.WasPressedThisFrame())
        {
            jumpRequested = true;
        }
    }

    private void FixedUpdate()
    {
        Vector3 velocity = rb.linearVelocity;
        float x = moveInput * speed;
        float y = velocity.y;

        if (jumpRequested && IsGrounded)
        {
            y = jumpForce;
        }
        jumpRequested = false;

        if (y < 0f && !IsGrounded)
        {
            rb.AddForce(Vector3.down * fallAcceleration, ForceMode.Acceleration);
        }

        rb.linearVelocity = new Vector3(x, y, velocity.z);
    }

    public void OnRoundStarted()
    {
        rb.position = spawnPosition;
        rb.rotation = spawnRotation;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        moveInput = 0f;
        jumpRequested = false;
        controlEnabled = true;
    }

    public void OnRoundEnded(RoundResult result)
    {
        controlEnabled = false;
        moveInput = 0f;
        jumpRequested = false;
    }
}
