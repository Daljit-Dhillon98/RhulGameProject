using NUnit.Framework;
using UnityEngine;

public class PlayerInputTests
{
    private GameObject playerObject;
    private PlayerMovement playerMovement;
    private MockPlayerInput mockInput;

    [SetUp]
    public void Setup()
    {
        // Create a new GameObject and add the PlayerMovement component for each test
        playerObject = new GameObject();
        playerMovement = playerObject.AddComponent<PlayerMovement>();

        // Initialize MockPlayerInput
        mockInput = new MockPlayerInput();
        playerMovement.input = mockInput;  // Assign the mocked input handler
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
        // Arrange: Simulate pressing the "W" key
        mockInput.SetKeyState(KeyCode.W, true);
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
        // Arrange: Simulate pressing the "A" key
        mockInput.SetKeyState(KeyCode.A, true);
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
        // Arrange: Simulate pressing the "S" key
        mockInput.SetKeyState(KeyCode.S, true);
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
        // Arrange: Simulate pressing the "D" key
        mockInput.SetKeyState(KeyCode.D, true);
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
        // Arrange: Simulate pressing the "W" and "D" keys simultaneously
        mockInput.SetKeyState(KeyCode.W, true);
        mockInput.SetKeyState(KeyCode.D, true);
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
        Vector3 initialPosition = playerObject.transform.position;

        // Act: Call HandleInput and MovePlayer without any input
        playerMovement.HandleInput();
        playerMovement.MovePlayer();

        // Assert: Check that the player did not move
        Assert.AreEqual(initialPosition, playerObject.transform.position);
    }
}
