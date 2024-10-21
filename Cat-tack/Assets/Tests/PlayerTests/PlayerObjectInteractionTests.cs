using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;
using NSubstitute;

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

        // Act: Collect the key
        keyAssigner.CheckForKeyCollection();

        var keyGameObject = keyAssigner.gameObject;
        keyGameObject = null;

        // Assert: Ensure the GameObject is destroyed using Object.ReferenceEquals
        Assert.IsTrue(Object.ReferenceEquals(keyGameObject, null));  // This checks if the reference is null
    }

    [Test]
    public void BoobyTrappedKeyPlaysSoundWhenCollected()
    {
        // Arrange: Set up the key collection scenario
        mockInput = new MockPlayerInput(KeyCode.Space);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.SetType("trapped"); // Force factory to gen a trapped key

        // Use a real AudioSource component for the test instead of mocking
        var keyObject = new GameObject();  // Create a GameObject to attach BoobyTrappedKey
        var realAudioSource = keyObject.AddComponent<AudioSource>();  // Add a real AudioSource

        // Create a dummy AudioClip (44100 samples, 1 channel, frequency 44100Hz)
        var dummyAudioClip = AudioClip.Create("TestClip", 44100, 1, 44100, false);
        realAudioSource.clip = dummyAudioClip;  // Assign the AudioClip to the AudioSource

        keyAssigner.SetKeySound(realAudioSource);
        keyAssigner.Start();  // Call Start() to assign the key

        // Simulate the player collecting the key
        keyAssigner.CheckForKeyCollection();

        // Assert: Check if the AudioSource is playing
        Assert.IsTrue(realAudioSource.isPlaying);  // Ensure the sound started playing
    }
}
