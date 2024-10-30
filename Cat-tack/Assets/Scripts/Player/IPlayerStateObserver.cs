using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IPlayerStateObserver
{
    void OnPlayerExposed(Vector3 playerPosition);
}
