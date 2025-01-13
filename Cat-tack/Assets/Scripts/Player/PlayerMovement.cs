using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;
    public Transform cameraTransform;  // Reference to the main camera
    public float speed = 5f;  // Speed of movement, adjustable in the Inspector
    public float deceleration = 5f;  // Deceleration factor, adjustable in the Inspector
    private Vector3 movementDirection;  // Direction the player will move in
    private Rigidbody rb;  // Reference to the Rigidbody component
    private bool canMove = true; // Toggle when player is allowed to move
    public Animator playerAnim;  // Reference to the Animator component

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        // Ensure Rigidbody is not kinematic since we are using physics for movement
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.freezeRotation = true;  // Prevent rotation to avoid unwanted tilting
        }

        // Ensure input is assigned to a default implementation if not already set
        input ??= new PlayerInput();

        // Assign the main camera if it's not already assigned in the Inspector
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (canMove)
        {
            HandleInput();  // Capture input for directional movement
        }
    }

    void FixedUpdate()
    {
        MovePlayer();  // Move the player based on input direction in FixedUpdate for physics
        DecelerateIfNoInput();  // Gradually decelerate if no input is given
    }

    public void HandleInput()
    {
        // Get horizontal and vertical input
        float moveX = input.GetAxis("Horizontal");
        float moveZ = input.GetAxis("Vertical");

        // Calculate movement direction relative to the camera's orientation
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        // Ignore vertical component to keep movement horizontal
        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // Calculate the movement direction relative to the camera's forward and right directions
        movementDirection = (forward * moveZ + right * moveX).normalized;
        if (movementDirection.magnitude > 0.1f)
        {
            playerAnim.SetBool("Walk", true);
        }
        else
        {
            playerAnim.SetBool("Walk", false);
        }
    }

    public void MovePlayer()
    {
        // Move only if there is input
        if (movementDirection.magnitude > 0)
        {
            // Apply movement using Rigidbody velocity, maintaining Y velocity for gravity
            rb.velocity = movementDirection * speed + new Vector3(0, rb.velocity.y, 0);
        }
    }

    private void DecelerateIfNoInput()
    {
        // If no movement keys are pressed, gradually reduce velocity
        if (!input.GetKey(KeyCode.W) && !input.GetKey(KeyCode.A) &&
            !input.GetKey(KeyCode.S) && !input.GetKey(KeyCode.D))
        {
            // Smoothly decrease velocity towards zero on the X and Z axes
            Vector3 currentVelocity = rb.velocity;
            Vector3 targetVelocity = new Vector3(0, currentVelocity.y, 0);  // Preserve Y component

            rb.velocity = Vector3.Lerp(currentVelocity, targetVelocity, deceleration * Time.fixedDeltaTime);
        }
    }

    public void DisableMovement()
    {
        canMove = false;
    }

    public void EnableMovement()
    {
        canMove = true;
    }
}
