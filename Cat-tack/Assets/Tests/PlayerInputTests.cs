using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PlayerInputTests
{
    private GameObject playerObject;
    private PlayerMovement playerMovement;

    [SetUp]
    public void Setup()
    {
        // Create a new GameObject and add the PlayerMovement component for each test
        playerObject = new GameObject();
        playerMovement = playerObject.AddComponent<PlayerMovement>();
    }

    [Test]
    public void PlayerReadsWKeyForForwardMovement()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key
        playerMovement.input = new MockPlayerInput(KeyCode.W);

        // Act: Call the HandleInput method
        playerMovement.HandleInput();

        // Assert: Check if LastDirection is set to Vector3.forward
        Assert.AreEqual(Vector3.forward, playerMovement.LastDirection);
    }

    [Test]
    public void PlayerReadsAKeyForForwardMovement()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key
        playerMovement.input = new MockPlayerInput(KeyCode.A);

        // Act: Call the HandleInput method
        playerMovement.HandleInput();

        // Assert: Check if LastDirection is set to Vector3.forward
        Assert.AreEqual(Vector3.left, playerMovement.LastDirection);
    }

    [Test]
    public void PlayerReadsSKeyForForwardMovement()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key
        playerMovement.input = new MockPlayerInput(KeyCode.S);

        // Act: Call the HandleInput method
        playerMovement.HandleInput();

        // Assert: Check if LastDirection is set to Vector3.forward
        Assert.AreEqual(Vector3.back, playerMovement.LastDirection);
    }

    [Test]
    public void PlayerReadsDKeyForForwardMovement()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key
        playerMovement.input = new MockPlayerInput(KeyCode.W);

        // Act: Call the HandleInput method
        playerMovement.HandleInput();

        // Assert: Check if LastDirection is set to Vector3.forward
        Assert.AreEqual(Vector3.right, playerMovement.LastDirection);
    }
}
