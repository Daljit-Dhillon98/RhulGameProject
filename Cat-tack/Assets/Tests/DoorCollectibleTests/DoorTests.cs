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
    public void DoorCanTransitionToOpenState()
    {
        // Act: Open the door
        door.OpenDoor();

        // Assert: The door should now be in the open state
        Assert.IsInstanceOf<DoorOpenState>(door.CurrentState);
    }

    [Test]
    public void DoorCanTransitionBackToClosedState()
    {
        // Arrange: First open the door
        door.OpenDoor();

        // Act: Now close the door
        door.CloseDoor();

        // Assert: The door should now be back in the closed state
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

        // Assert: Ensure the door is now in the open state
        Assert.IsInstanceOf<DoorOpenState>(door.CurrentState);
    }
}

