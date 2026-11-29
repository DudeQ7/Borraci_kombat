using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public InputActionReference moveAction, punchAction, jumpAction;
    private float moveX,X,Y,Z;
    private int count = 0;
    public float speed = 5f,jumpForce =10f;
    private bool jumpRequested; 
    private bool isGrounded => count >0;
   
    void Start()
    {
        rb = GetComponent<Rigidbody>();    
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            count++;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (count >0)
        {
            count--;
        }
    }
    void OnEnable()
    {
        moveAction.action.Enable();
        punchAction.action.Enable();
        jumpAction.action.Enable();
    }
    void OnDisable()
    {
        moveAction.action.Disable();
        punchAction.action.Disable();
        jumpAction.action.Disable();
    }
    void Update()
    {
        moveX = moveAction.action.ReadValue<float>();
        bool jumpPressed = jumpAction.action.WasPressedThisFrame();
        if (jumpPressed)
        {
            jumpRequested = true;
        }
    }
    void FixedUpdate()
    {
        X = moveX * speed;
        Y = rb.linearVelocity.y;
        Z = rb.linearVelocity.z;
        if ((jumpRequested)&&(isGrounded))
        {
            Y = jumpForce;
        }
        jumpRequested = false;
        if ((Y < 0) && (!isGrounded)) 
            {
                rb.AddForce(Vector3.down * 10f, ForceMode.Acceleration);    
            }
        rb.linearVelocity = new Vector3(X, Y, Z);
        
    }
}

