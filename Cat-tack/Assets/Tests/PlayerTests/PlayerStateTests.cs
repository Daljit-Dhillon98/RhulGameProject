using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;

public class PlayerStates : MonoBehaviour
{
    private Player pstates;

    [SetUp]
    public void SetUp()
    {
        pstates = new Player();
    }

    [Test]
    public void PlayerStartsInRoamingState()
    {
        // Assert: The player should start in the roaming state
        Assert.IsInstanceOf<PlayerRoamingState>(pstates.CurrentState);
    }

    [Test]
    public void PlayerEntersExposedStateWithTrappedKey()
    {
        pstates.OnKeyCollected();

        // Assert: The player should change to the exposed state upon collecting trapped key
        Assert.IsInstanceOf<PlayerExposedState>(pstates.CurrentState);
    }

}
