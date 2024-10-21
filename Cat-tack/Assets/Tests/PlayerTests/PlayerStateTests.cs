using NUnit.Framework;
using UnityEngine;

public class PlayerStatesTests
{
    private GameObject playerObject;
    private Player player;
    private GameObject keyObject;
    private RandomKeyAssigner keyAssigner;
    private MockPlayerInput mockInput;

    [SetUp]
    public void SetUp()
    {
        // Create a new GameObject and add the Player component
        playerObject = new GameObject("Player");
        player = playerObject.AddComponent<Player>();

        // Create a new GameObject for the key and assign the RandomKeyAssigner component
        keyObject = new GameObject("Key");
        keyAssigner = keyObject.AddComponent<RandomKeyAssigner>();

        // Initialize MockPlayerInput with no key initially pressed
        mockInput = new MockPlayerInput();

        // Assign mock input to the key assigner and player if needed
        keyAssigner.input = mockInput;

        // Setup player state manually for the test
        player.SetState(new PlayerRoamingState());
    }

    [Test]
    public void PlayerStartsInRoamingState()
    {
        // Assert: The player should start in the roaming state
        Assert.IsInstanceOf<PlayerRoamingState>(player.CurrentState);
    }

    [Test]
    public void PlayerEntersExposedStateWithTrappedKey()
    {
        // Arrange: Create and configure a BoobyTrappedKey
        keyAssigner.SetType("trapped");
        mockInput.SetKeyState(KeyCode.Space, true);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);

        // Initialize the RandomKeyAssigner
        keyAssigner.Start();

        // Act: Simulate the player collecting the key
        keyAssigner.CheckForKeyCollection();

        // Assert: The player should transition to the exposed state
        Assert.IsInstanceOf<PlayerExposedState>(player.CurrentState);
    }
}
