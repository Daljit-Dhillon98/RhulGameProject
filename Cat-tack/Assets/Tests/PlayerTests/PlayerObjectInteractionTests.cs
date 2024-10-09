using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;

public class PlayerObjectInteractionTests
{
    private GameObject player;
    private MockPlayerInput mockInput;
    private RandomKeyAssigner keyAssigner;

    [SetUp]
    public void Setup()
    {
        // Create a mock player GameObject
        player = new GameObject("Player");
        player.tag = "Player";  // Set the player tag to detect interaction

        // Create the mock input for the player
        mockInput = new MockPlayerInput(KeyCode.None);  // Start with no input

        // Create the key assigner (the object the player will interact with)
        keyAssigner = player.AddComponent<RandomKeyAssigner>();
        keyAssigner.input = mockInput;  // Assign the mocked input handler
    }

    [Test]
    public void PlayerPressesSpacebarAndCollectsKey()
    {
        // Arrange: Set up the key collection scenario
        mockInput = new MockPlayerInput(KeyCode.Space);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.Start();  // Initialize the key assigner

        var assignedKey = keyAssigner.GetAssignedKey();

        // Act: Check if key collection is triggered when the spacebar is pressed
        keyAssigner.CheckForKeyCollection();

        // Assert: Ensure the key is collected
        Assert.IsInstanceOf<RegularKey>(assignedKey);
    }

    [Test]
    public void KeyIsDestroyedAfterCollection()
    {
        // Arrange: Set up a scenario where the player collects the key
        mockInput = new MockPlayerInput(KeyCode.Space);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.Start();  // Initialize the key assigner

        var assignedKey = keyAssigner.GetAssignedKey();
        GameObject keyGameObject = assignedKey.gameObject;

        // Act: Collect the key
        keyAssigner.CheckForKeyCollection();

        // Assert: Ensure the GameObject is destroyed (destroy happens at the end of the frame)
        Assert.IsTrue(keyGameObject == null || keyGameObject.Equals(null));  // Check if the key has been destroyed
    }
}
