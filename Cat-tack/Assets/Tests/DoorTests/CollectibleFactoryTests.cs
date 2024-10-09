using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollectibleFactoryTests
{
    [Test]
    public void CollectibleFactoryCreatesRegularKey()
    {
        // Act: Use the factory to create a RegularKey
        Collectible collectible = CollectibleFactory.CreateCollectible("RegularKey");

        // Assert: The collectible should be a RegularKey
        Assert.IsInstanceOf<RegularKey>(collectible);
    }

    [Test]
    public void CollectibleFactoryCreatesBoobyTrappedKey()
    {
        // Act: Use the factory to create a BoobyTrappedKey
        Collectible collectible = CollectibleFactory.CreateCollectible("BoobyTrappedKey");

        // Assert: The collectible should be a BoobyTrappedKey
        Assert.IsInstanceOf<BoobyTrappedKey>(collectible);
    }

    [Test]
    public void RegularKeyNotifiesObserversWhenCollected()
    {
        // Arrange: Create a RegularKey and add the Door as an observer
        RegularKey key = new RegularKey();
        Door door = new Door();
        key.AddObserver(door);

        // Act: Collect the key
        key.Collect();

        // Assert: The door should now be in the open state
        Assert.IsInstanceOf<DoorOpenState>(door.CurrentState);
    }
}
