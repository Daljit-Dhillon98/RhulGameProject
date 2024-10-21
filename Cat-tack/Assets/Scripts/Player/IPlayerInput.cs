using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IPlayerInput
{
    bool GetKey(KeyCode key);
    float GetAxis(string axisName);
}
