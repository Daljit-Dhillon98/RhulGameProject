using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour, IKeyObserver
{
    private IPlayerState currentState;

    public IPlayerState CurrentState => currentState;  // Expose the current state for testing

    void Start()
    {
        // Start in roaming state
        currentState = new PlayerRoamingState();
        currentState.EnterState(this);
    }

    public void SetState(IPlayerState newState)
    {
        currentState.ExitState(this);
        currentState = newState;
        currentState.EnterState(this);
    }

    public void OnKeyCollected()
    {
        SetState(new PlayerExposedState());
    }
}
