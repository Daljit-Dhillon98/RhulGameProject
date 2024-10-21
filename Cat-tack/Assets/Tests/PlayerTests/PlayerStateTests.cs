using NUnit.Framework;
using UnityEngine;

public class PlayerStatesTests
{
    private GameObject playerObject;
    private Player player;
    private RandomKeyAssigner key;
    private MockPlayerInput mockInput;

    [SetUp]
    public void SetUp()
    {
        // Create a new GameObject and add the Player component
        playerObject = new GameObject();
        player = playerObject.AddComponent<Player>();
        key = new RandomKeyAssigner();
        mockInput = new MockPlayerInput(KeyCode.None);  // Start with no input
    }

    [Test]
    public void PlayerStartsInRoamingState()
    {
        player.SetState(new PlayerRoamingState());
        // Assert: The player should start in the roaming state
        Assert.IsInstanceOf<PlayerRoamingState>(player.CurrentState);
    }

    [Test]
    public void PlayerEntersExposedStateWithTrappedKey()
    {
        player.SetState(new PlayerRoamingState());
        key.SetType("trapped");
        mockInput = new MockPlayerInput(KeyCode.Space);  // Simulate pressing the spacebar
        key.Start();
        key.SetPlayerNear(true);
        // Arrange: Create a BoobyTrappedKey instance
        key.CheckForKeyCollection();

        // Assert: The player should transition to the exposed state
        Assert.IsInstanceOf<PlayerExposedState>(player.CurrentState);
    }
}
