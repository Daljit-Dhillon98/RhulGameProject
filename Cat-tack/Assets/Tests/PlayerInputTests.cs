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

    [Test]
    public void PlayerReadsAKeyForLeftMovement()
    {
        // Arrange
        var player = new GameObject().AddComponent<PlayerMovement>();
        player.input = new MockPlayerInput(KeyCode.A);

        // Act
        player.HandleInput();

        // Assert
        Assert.AreEqual(Vector3.left, player.LastDirection);
    }

    [Test]
    public void PlayerReadsSKeyForBackwardMovement()
    {
        // Arrange
        var player = new GameObject().AddComponent<PlayerMovement>();
        player.input = new MockPlayerInput(KeyCode.S);

        // Act
        player.HandleInput();

        // Assert
        Assert.AreEqual(Vector3.back, player.LastDirection);
    }

    [Test]
    public void PlayerReadsDKeyForRightMovement()
    {
        // Arrange
        var player = new GameObject().AddComponent<PlayerMovement>();
        player.input = new MockPlayerInput(KeyCode.D);

        // Act
        player.HandleInput();

        // Assert
        Assert.AreEqual(Vector3.right, player.LastDirection);
    }
}
