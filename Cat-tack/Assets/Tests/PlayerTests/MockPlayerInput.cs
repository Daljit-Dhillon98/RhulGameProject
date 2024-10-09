using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MockPlayerInput : IPlayerInput
{
    private HashSet<KeyCode> simulatedKeys;

    public MockPlayerInput(params KeyCode[] keys)
    {
        simulatedKeys = new HashSet<KeyCode>(keys);
    }

    public bool GetKey(KeyCode key)
    {
        return simulatedKeys.Contains(key);
    }
}

