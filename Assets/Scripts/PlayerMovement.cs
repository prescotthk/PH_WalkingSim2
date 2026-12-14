using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public Transform orientation;
    private float horizontalInput;
    private float verticalInput;

    private Vector3 moveDirection;

    private Rigidbody rb;

    public float groundDrag;

    [Header("Jump Stuff")]
    public float jumpForce;
    [SerializeField] private Key jump = Key.Space;

    [Header("GroundCheck")]
    public float playerHeight;
    public LayerMask groundLayer;
    bool grounded;

    
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;
    }

    void Update()
    {
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.5f, groundLayer);

        if (Keyboard.current[jump].wasPressedThisFrame)
        {
            Debug.Log("Jumped");
            Jump();
        }

        MyInput();

        if (grounded)
        {
            rb.linearDamping = groundDrag;
            moveSpeed = 50f;
        }
        else
        {
            rb.linearDamping = 3;
            moveSpeed = 5f;
        }
        SpeedControl();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }
    
    private void MyInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
    }

    private void MovePlayer()
    {
        //Calculating movement direction
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;

        rb.AddForce(moveDirection.normalized * moveSpeed * 10f, ForceMode.Force);
    }

    private void SpeedControl()
    {  
        //Checking Velocity, if > max velocity, set to max velocity
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (flatVelocity.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVelocity.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }

    private void Jump()
    {
        //Reset Y Velocity
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        
        //Jump
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
    }
}
