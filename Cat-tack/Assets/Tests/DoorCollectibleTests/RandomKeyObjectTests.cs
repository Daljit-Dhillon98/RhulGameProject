using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RandomKeyObjectTests : MonoBehaviour
{
    private GameObject keyObject;
    private RandomKeyAssigner keyAssigner;

    [SetUp]
    public void Setup()
    {
        // Set up a GameObject and assign the RandomKeyAssigner script
        keyObject = new GameObject();
        keyAssigner = keyObject.AddComponent<RandomKeyAssigner>();
    }

    [Test]
    public void ObjectIsAssignedRegularKey()
    {
        // Arrange: Control randomness to ensure RegularKey is assigned
        Random.InitState(0);  // Seed for consistency
        keyAssigner.Start();  // Call Start() to assign the key

        // Act: Check if the assigned key is of type RegularKey
        var assignedKey = keyAssigner.GetAssignedKey();

        // Assert: The assigned key should be a RegularKey
        Assert.IsInstanceOf<RegularKey>(assignedKey);
    }

    [Test]
    public void ObjectIsAssignedBoobyTrappedKey()
    {
        // Arrange: Control randomness to ensure BoobyTrappedKey is assigned
        Random.InitState(1);  // Seed for consistency
        keyAssigner.Start();  // Call Start() to assign the key

        // Act: Check if the assigned key is of type BoobyTrappedKey
        var assignedKey = keyAssigner.GetAssignedKey();

        // Assert: The assigned key should be a BoobyTrappedKey
        Assert.IsInstanceOf<BoobyTrappedKey>(assignedKey);
    }

    [Test]
    public void PlayerCollectsRegularKeyAndDoorOpens()
    {
        // Arrange: Set up a RegularKey and a Door as an observer
        Random.InitState(0);  // Seed to ensure RegularKey is created
        Door door = new Door();
        keyAssigner.Start();
        var assignedKey = keyAssigner.GetAssignedKey();
        if (assignedKey is RegularKey regularKey)
        {
            regularKey.AddObserver(door);
        }

        // Act: Simulate player interaction with the object (key collection)
        keyAssigner.OnTriggerEnter(new GameObject().AddComponent<Collider>());

        // Assert: The door should now be in the open state
        Assert.IsInstanceOf<DoorOpenState>(door.CurrentState);
    }

    [TearDown]
    public void Teardown()
    {
        Object.Destroy(keyObject);
    }
}
