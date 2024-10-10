using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, IKeyObserver
{
    private IDoorState currentState;

    public IDoorState CurrentState => currentState;  // Expose the current state for testing

    public Door()
    {
        // The door starts in the closed state
        currentState = new DoorClosedState();
    }

    public void SetState(IDoorState newState)
    {
        currentState = newState;
    }

    public void OpenDoor()
    {
        currentState.Open(this);

    }

    public void CloseDoor()
    {
        currentState.Close(this);
    }

    public void DestroyDoor()
    {
        Destroy(gameObject);
    }

    // Observer method: Called when the key is collected
    public void OnKeyCollected()
    {
        OpenDoor();
    }
}
