using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;
    public float speed = 5f;  // Speed of movement, adjustable in the Inspector
    private Vector3 movementDirection;  // Direction the player will move in

    void Update()
    {
        HandleInput();  // Capture input for directional movement
        MovePlayer();   // Move the player based on input direction
    }

    // HandleInput captures input from both axes for smooth, directional movement
    public void HandleInput()
    {
        // Get horizontal and vertical input (for smoother directional movement)
        float moveX = Input.GetAxis("Horizontal");  // Left (-1) / Right (+1)
        float moveZ = Input.GetAxis("Vertical");    // Forward (+1) / Backward (-1)

        // Create a movement direction vector based on input
        movementDirection = new Vector3(moveX, 0, moveZ).normalized;
    }

    // MovePlayer moves the player based on the input direction and speed
    public void MovePlayer()
    {
        // Only move if there is input
        if (movementDirection.magnitude > 0)
        {
            // Move the player in the direction of the input vector
            transform.Translate(movementDirection * speed * Time.deltaTime, Space.World);
        }
    }
}



