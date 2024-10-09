using NUnit.Framework;
using UnityEngine;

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

    [TearDown]
    public void Teardown()
    {
        // Clean up after each test
        Object.DestroyImmediate(playerObject);
    }

    [Test]
    public void PlayerMovesForwardWhenWKeyPressed()
    {
        // Arrange: Set a mock input that simulates forward movement and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.W);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer to simulate movement
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player moved forward
        Vector3 expectedPosition = initialPosition + Vector3.forward * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesLeftWhenAKeyPressed()
    {
        // Arrange: Set a mock input that simulates left movement and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.A);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer to simulate movement
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player moved left
        Vector3 expectedPosition = initialPosition + Vector3.left * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesBackwardWhenSKeyPressed()
    {
        // Arrange: Set a mock input that simulates backward movement and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.S);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer to simulate movement
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player moved backward
        Vector3 expectedPosition = initialPosition + Vector3.back * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesRightWhenDKeyPressed()
    {
        // Arrange: Set a mock input that simulates right movement and set a known speed
        playerMovement.input = new MockPlayerInput(KeyCode.D);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer to simulate movement
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player moved right
        Vector3 expectedPosition = initialPosition + Vector3.right * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerMovesDiagonallyWhenWAndDKeysPressed()
    {
        // Arrange: Set a mock input that simulates diagonal forward-right movement
        playerMovement.input = new MockPlayerInput(KeyCode.W, KeyCode.D);
        playerMovement.speed = 5f;  // Set movement speed
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer to simulate movement
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player moved diagonally (forward-right)
        Vector3 expectedDirection = (Vector3.forward + Vector3.right).normalized;
        Vector3 expectedPosition = initialPosition + expectedDirection * playerMovement.speed * Time.deltaTime;
        Assert.AreEqual(expectedPosition, playerObject.transform.position);
    }

    [Test]
    public void PlayerDoesNotMoveWhenNoKeyIsPressed()
    {
        // Arrange: No keys are pressed, and we check for zero movement
        playerMovement.input = new MockPlayerInput(KeyCode.None);
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer without any input
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player did not move
        Assert.AreEqual(initialPosition, playerObject.transform.position);
    }
}
