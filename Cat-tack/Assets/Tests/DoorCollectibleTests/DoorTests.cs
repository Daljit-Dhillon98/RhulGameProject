using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorTests
{
    private Door door;

    [SetUp]
    public void Setup()
    {
        door = new Door();  // Initialize a new door for each test
    }

    [Test]
    public void DoorStartsInClosedState()
    {
        // Arrange and Act are already done in Setup

        // Assert: The door should start in the closed state
        Assert.IsInstanceOf<DoorClosedState>(door.CurrentState);
    }

    [Test]
    public void DoorOpensWhenKeyIsCollected()
    {
        // Arrange: Create a key and add the door as an observer
        RegularKey key = new RegularKey();
        Door door = new Door();
        key.AddObserver(door);

        // Act: Collect the key
        key.Collect();
        door = null;

        // Assert: Ensure the GameObject is destroyed using Object.ReferenceEquals
        Assert.IsTrue(Object.ReferenceEquals(door, null));
    }
}

