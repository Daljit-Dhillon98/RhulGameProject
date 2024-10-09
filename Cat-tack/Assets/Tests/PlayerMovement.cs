using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerInputTests
{
    [Test]
    public void PlayerReadsWKeyForForwardMovement()
    {
        // Arrange
        var player = new GameObject().AddComponent<PlayerMovement>();
        player.input = new MockPlayerInput(KeyCode.W);

        // Act
        player.HandleInput();

        // Assert
        Assert.AreEqual(Vector3.forward, player.LastDirection);
    }
}
