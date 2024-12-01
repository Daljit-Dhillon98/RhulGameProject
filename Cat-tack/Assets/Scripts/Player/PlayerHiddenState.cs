using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerHiddenState : IPlayerState
{
    public void EnterState(Player player)
    {
        player.GetComponent<PlayerMovement>().DisableMovement();
    }
    public void ExitState(Player player)
    {
        player.GetComponent<PlayerMovement>().EnableMovement();
    }
}
