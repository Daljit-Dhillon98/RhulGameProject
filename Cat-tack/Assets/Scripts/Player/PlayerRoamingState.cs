using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerRoamingState : IPlayerState
{
    public void EnterState(Player player)
    {
        Debug.Log("Add green transition.");
    }
    public void ExitState(Player player)
    {
        Debug.Log("Add green transition.");
    }
}
