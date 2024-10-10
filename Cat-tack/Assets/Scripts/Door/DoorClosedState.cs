using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorClosedState : IDoorState
{
    public void Open(Door door)
    {
        door.SetState(new DoorOpenState());
        Debug.Log("The door is now open.");
        door.DestroyDoor();
    }

    public void Close(Door door)
    {
        Debug.Log("The door is already closed.");
    }
}
