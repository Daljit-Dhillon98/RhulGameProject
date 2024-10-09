using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;  // Interface to allow mocking of input for tests
    public Vector3 LastDirection { get; private set; }  // Track last movement direction
    public float speed = 5f;  // Speed of movement

    void Awake()
    {
        if (input == null)
            input = new PlayerInput();  // Default to real input during gameplay
    }

    void Update()
    {
        HandleInput();
        MovePlayer();
    }

    public void HandleInput()
    {
        if (input.GetKey(KeyCode.W))
            LastDirection = Vector3.forward;
        else if (input.GetKey(KeyCode.A))
            LastDirection = Vector3.left;
        else if (input.GetKey(KeyCode.S))
            LastDirection = Vector3.back;
        else if (input.GetKey(KeyCode.D))
            LastDirection = Vector3.right;
        else
            LastDirection = Vector3.zero;  // No movement if no key is pressed
    }

    public void MovePlayer()
    {
        // Apply the movement to the player's transform
        if (LastDirection != Vector3.zero)
        {
            transform.Translate(LastDirection * speed * Time.deltaTime);
        }
    }
}



