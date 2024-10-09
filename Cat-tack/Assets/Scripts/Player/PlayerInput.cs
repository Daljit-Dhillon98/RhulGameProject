using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInput : IPlayerInput
{
    public bool GetKey(KeyCode key)
    {
        return Input.GetKey(key);  // Actual input check in gameplay
    }
}

