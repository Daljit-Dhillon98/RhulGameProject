using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IKeyObserver
{
    private IPlayerState currentState;

    public IPlayerState CurrentState => currentState;  // Expose the current state for testing

    public Player()
    {
        // The door starts in the closed state
        currentState = new PlayerRoamingState();
    }

    public void SetState(IPlayerState newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    public void OnKeyCollected()
    {
        throw new System.NotImplementedException();
    }
}
