using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Door : MonoBehaviour, IKeyObserver
{
    private IDoorState currentState;
    private int regularKeysCollected = 0;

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
        regularKeysCollected++;
        Debug.Log($"Regular Key Collected: {regularKeysCollected}/3");

        if (regularKeysCollected >= 3)
        {
            OpenDoor(); // Open the door when 3 regular keys are collected
        }
    }
}
