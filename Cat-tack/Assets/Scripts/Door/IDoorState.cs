using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IDoorState
{
    void Open(Door door);
    void Close(Door door);
}
