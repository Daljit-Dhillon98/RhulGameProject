using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;
    public float speed = 5f;  // Speed of movement, adjustable in the Inspector
    public float deceleration = 5f;  // Deceleration factor, adjustable in the Inspector
    private Vector3 movementDirection;  // Direction the player will move in
    private Rigidbody rb;  // Reference to the Rigidbody component

    void Awake()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();

        // Ensure Rigidbody is not kinematic since we are using physics for movement
        if (rb != null)
        {
            rb.isKinematic = false;  // Disable kinematic mode
            rb.freezeRotation = true;  // Prevent the Rigidbody from rotating (optional, to avoid tilting)
        }

        // Ensure input is assigned to a default implementation if not already set
        input ??= new PlayerInput();  // Assign the default input implementation
    }

    void Update()
    {
        HandleInput();  // Capture input for directional movement
    }

    void FixedUpdate()
    {
        MovePlayer();   // Move the player based on input direction in FixedUpdate for physics
        DecelerateIfNoInput();  // Gradually decelerate if no input is given
    }

    // HandleInput captures input from both axes for smooth, directional movement
    public void HandleInput()
    {
        // Get horizontal and vertical input (for smoother directional movement)
        float moveX = input.GetAxis("Horizontal");  // Left (-1) / Right (+1)
        float moveZ = input.GetAxis("Vertical");    // Forward (+1) / Backward (-1)

        // Create a movement direction vector based on input
        movementDirection = new Vector3(moveX, 0, moveZ).normalized;
    }

    // MovePlayer moves the player based on the input direction and speed using Rigidbody velocity
    public void MovePlayer()
    {
        // Only move if there is input
        if (movementDirection.magnitude > 0)
        {
            // Move the player using Rigidbody's velocity
            rb.velocity = movementDirection * speed + new Vector3(0, rb.velocity.y, 0);  // Preserve Y velocity for jumping or gravity
        }
    }

    // Gradually decelerate the player when no keys are being pressed
    private void DecelerateIfNoInput()
    {
        // If no input keys are pressed, gradually reduce the player's movement direction
        if (!input.GetKey(KeyCode.W) && !input.GetKey(KeyCode.A) &&
            !input.GetKey(KeyCode.S) && !input.GetKey(KeyCode.D))
        {
            // Gradually decrease the player's velocity towards zero on the X and Z axes only
            Vector3 currentVelocity = rb.velocity;
            Vector3 targetVelocity = new Vector3(0, currentVelocity.y, 0);  // Target velocity (keeping Y-axis)

            // Smoothly decelerate towards zero using Lerp for a gradual stop
            rb.velocity = Vector3.Lerp(currentVelocity, targetVelocity, deceleration * Time.fixedDeltaTime);
        }
    }
}
