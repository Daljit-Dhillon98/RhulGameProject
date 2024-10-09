using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public IPlayerInput input;  // Interface to allow mocking of input for tests
    public Vector3 LastDirection { get; private set; }  // Track last movement direction

    void Awake()
    {
        if (input == null)
            input = new PlayerInput();  // Default to real input during gameplay
    }

    public void HandleInput()
    {
        if (input.GetKey(KeyCode.W))
            LastDirection = Vector3.forward;
    }
}


