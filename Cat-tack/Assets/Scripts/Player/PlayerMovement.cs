using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;              // Input abstraction for testing/flexibility
    public Transform cameraTransform;       // Reference to camera for movement orientation
    public float speed = 5f;                // Movement speed
    public float deceleration = 5f;         // How quickly the player slows down when not moving
    public Animator playerAnim;             // Reference to the player animation controller

    private Vector3 movementDirection;      // World-space direction the player should move in
    private CustomPhysics motor;            // Reference to the custom physics controller
    private bool canMove = true;            // Flag to enable/disable movement

    void Awake()
    {
        // Get reference to the custom physics system
        motor = GetComponent<CustomPhysics>();
        // Fallback input system if none provided
        input ??= new PlayerInput();

        // Automatically assign the camera if not set in the Inspector
        if (cameraTransform == null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        if (canMove)
        {
            HandleInput(); // Read directional input and update movement vector

            // Check if no input is being given and notify the physics system
            bool noInput = Mathf.Abs(input.GetAxis("Horizontal")) < 0.01f &&
                           Mathf.Abs(input.GetAxis("Vertical")) < 0.01f;

            if (noInput)
            {
                motor.OnInputStopped(); // Used to prevent falling mid-step
            }
        }
    }

    void FixedUpdate()
    {
        if (!canMove) return;

        // If there's input, move the player
        if (movementDirection.magnitude > 0)
        {
            motor.Move(movementDirection, speed);
        }
        else
        {
            // If no input, decelerate smoothly
            motor.Decelerate(deceleration);
        }
    }

    // Handles input from keyboard/controller and converts it into world-space movement.
    public void HandleInput()
    {
        float moveX = input.GetAxis("Horizontal");
        float moveZ = input.GetAxis("Vertical");

        // Get camera-facing direction and ignore vertical tilt
        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // Combine input with camera direction to get movement vector
        movementDirection = (forward * moveZ + right * moveX).normalized;
        // Update walking animation state
        playerAnim.SetBool("Walk", movementDirection.magnitude > 0.1f);
    }

    /// <summary>
    /// Disables all player movement and stops animations.
    /// Useful for cutscenes, interactions, or transitions.
    /// </summary>
    public void DisableMovement()
    {
        canMove = false;
        motor.Stop();
        playerAnim.SetBool("Walk", false);
    }

    // Re-enables player movement after being disabled.
    public void EnableMovement()
    {
        canMove = true;
    }
}
