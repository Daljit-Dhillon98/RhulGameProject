using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MockPlayerInput : IPlayerInput
{
    private KeyCode mockKey;

    public MockPlayerInput(KeyCode key)
    {
        mockKey = key;
    }

    public bool GetKey(KeyCode key)
    {
        return key == mockKey;  // Simulates a key press in tests
    }
}
