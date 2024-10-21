using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using NUnit.Framework;
using NSubstitute;

public class PlayerObjectInteractionTests
{
    private GameObject player;
    private MockPlayerInput mockInput;
    private GameObject keyObject;
    private RandomKeyAssigner keyAssigner;

    [SetUp]
    public void Setup()
    {
        // Create a mock player GameObject
        player = new GameObject("Player");
        player.tag = "Player";  // Set the player tag to detect interaction

        // Create the mock input for the player
        mockInput = new MockPlayerInput();  // Start with no input

        // Create the key assigner GameObject and assign the RandomKeyAssigner component
        keyObject = new GameObject("KeyAssigner");
        keyAssigner = keyObject.AddComponent<RandomKeyAssigner>();
        keyAssigner.input = mockInput;  // Assign the mocked input handler
    }

    [Test]
    public void PlayerPressesSpacebarAndCollectsKey()
    {
        // Arrange: Set up the key collection scenario
        mockInput.SetKeyState(KeyCode.Space, true);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.SetType("regular");  // Set the key type to "regular" for testing

        // Initialize the key assigner
        keyAssigner.Start();

        var assignedKey = keyAssigner.GetAssignedKey();

        // Act: Check if key collection is triggered when the spacebar is pressed
        keyAssigner.CheckForKeyCollection();

        // Assert: Ensure the key is collected and that it's of type RegularKey
        Assert.IsInstanceOf<RegularKey>(assignedKey);
    }

    [Test]
    public void KeyIsDestroyedAfterCollection()
    {
        // Arrange: Set up a scenario where the player collects the key
        mockInput.SetKeyState(KeyCode.Space, true);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.SetType("regular");  // Set the key type to "regular" for testing

        // Initialize the key assigner
        keyAssigner.Start();

        // Act: Collect the key
        keyAssigner.CheckForKeyCollection();

        // Assert: Ensure the GameObject is destroyed using Unity's reference check
        Assert.IsTrue(keyAssigner == null || keyAssigner.Equals(null));  // Check if the key assigner's GameObject has been destroyed
    }

    [Test]
    public void BoobyTrappedKeyPlaysSoundWhenCollected()
    {
        // Arrange: Set up the key collection scenario
        mockInput.SetKeyState(KeyCode.Space, true);  // Simulate pressing the spacebar
        keyAssigner.SetPlayerNear(true);  // Simulate that the player is near the key
        keyAssigner.SetType("trapped"); // Force factory to generate a trapped key

        // Use a real AudioSource component for the test instead of mocking
        var realAudioSource = keyObject.AddComponent<AudioSource>();  // Add a real AudioSource

        // Create a dummy AudioClip (44100 samples, 1 channel, frequency 44100Hz)
        var dummyAudioClip = AudioClip.Create("TestClip", 44100, 1, 44100, false);
        realAudioSource.clip = dummyAudioClip;  // Assign the AudioClip to the AudioSource

        keyAssigner.SetKeySound(realAudioSource);
        keyAssigner.Start();  // Call Start() to assign the key

        // Act: Simulate the player collecting the key
        keyAssigner.CheckForKeyCollection();

        // Assert: Check if the AudioSource is playing
        Assert.IsTrue(realAudioSource.isPlaying);  // Ensure the sound started playing
    }
}
