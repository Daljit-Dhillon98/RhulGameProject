using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;

public class PlayerStates : MonoBehaviour
{
    private GameObject player;
    private MockPlayerInput mockInput;
    private RandomKeyAssigner keyAssigner;
    private Player pstates;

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

        pstates = new Player(); // Instantiates a new player for each test
    }

    [Test]
    public void PlayerStartsInRoamingState()
    {
        // Arrange and Act are already done in Setup

        // Assert: The door should start in the closed state
        Assert.IsInstanceOf<PlayerRoamingState>(pstates.CurrentState);
    }

}
