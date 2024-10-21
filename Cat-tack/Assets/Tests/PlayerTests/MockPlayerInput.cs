using System.Collections.Generic;
using UnityEngine;

public class MockPlayerInput : IPlayerInput
{
    private Dictionary<KeyCode, bool> keyStates = new Dictionary<KeyCode, bool>();
    private float horizontalAxis = 0f;
    private float verticalAxis = 0f;

    // Method to set key states for testing
    public void SetKeyState(KeyCode key, bool isPressed)
    {
        keyStates[key] = isPressed;
    }

    // Method to set axis values for testing
    public void SetAxisState(string axisName, float value)
    {
        if (axisName == "Horizontal")
        {
            horizontalAxis = value;
        }
        else if (axisName == "Vertical")
        {
            verticalAxis = value;
        }
    }

    // IPlayerInput implementation for GetKey
    public bool GetKey(KeyCode key)
    {
        return keyStates.ContainsKey(key) && keyStates[key];
    }

    // IPlayerInput implementation for GetAxis
    public float GetAxis(string axisName)
    {
        if (axisName == "Horizontal")
        {
            return horizontalAxis;
        }
        else if (axisName == "Vertical")
        {
            return verticalAxis;
        }
        return 0f;
    }
}
