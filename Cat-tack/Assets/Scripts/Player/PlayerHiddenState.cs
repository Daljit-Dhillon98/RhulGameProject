using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHiddenState : IPlayerState
{
    public void EnterState(Player player)
    {
        Debug.Log("Add blue transition.");
    }
    public void ExitState(Player player)
    {
        Debug.Log("Add blue transition.");
    }
}
