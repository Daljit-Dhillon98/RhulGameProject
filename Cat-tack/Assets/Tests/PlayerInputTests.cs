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

    [Test]
    public void PlayerMovesForwardWhenWKeyPressed()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.W);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call the HandleInput and MovePlayer methods
        playerMovement.HandleInput();
        playerMovement.MovePlayer();  // Move the player

        // Assert: Check if the player moved in the correct direction by the correct amount
        Vector3 expectedPosition = initialPosition + Vector3.forward * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesForwardWhenAKeyPressed()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.A);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call the HandleInput and MovePlayer methods
        playerMovement.HandleInput();
        playerMovement.MovePlayer();  // Move the player

        // Assert: Check if the player moved in the correct direction by the correct amount
        Vector3 expectedPosition = initialPosition + Vector3.left * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesForwardWhenSKeyPressed()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.S);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call the HandleInput and MovePlayer methods
        playerMovement.HandleInput();
        playerMovement.MovePlayer();  // Move the player

        // Assert: Check if the player moved in the correct direction by the correct amount
        Vector3 expectedPosition = initialPosition + Vector3.back * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesForwardWhenDKeyPressed()
    {
        // Arrange: Set a mock input that simulates pressing the 'W' key and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.D);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call the HandleInput and MovePlayer methods
        playerMovement.HandleInput();
        playerMovement.MovePlayer();  // Move the player

        // Assert: Check if the player moved in the correct direction by the correct amount
        Vector3 expectedPosition = initialPosition + Vector3.right * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }
}
