using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerExposedState : IPlayerState
{
    public void EnterState(Player player)
    {
        Debug.Log("Add red transition.");
    }
    public void ExitState(Player player)
    {
        Debug.Log("Add red transition.");
    }
}
