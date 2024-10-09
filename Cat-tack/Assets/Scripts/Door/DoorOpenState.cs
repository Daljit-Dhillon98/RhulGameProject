using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpenState : IDoorState
{
    public void Open(Door door)
    {
        Debug.Log("The door is already open.");
    }

    public void Close(Door door)
    {
        door.SetState(new DoorClosedState());
        Debug.Log("The door is now closed.");
    }
}
