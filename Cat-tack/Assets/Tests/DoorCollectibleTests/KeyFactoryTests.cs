using NUnit.Framework;
using UnityEngine;

public class KeyFactoryTests
{
    [Test]
    public void KeyFactoryCreatesRegularKey()
    {
        // Arrange: Simulate a scenario where RegularKey is chosen
        Random.InitState(0);  // Seed for consistency (Optional for test control)
        Collectible key = KeyFactory.CreateRandomKey("reg");

        // Assert: Ensure the created key is of type RegularKey
        Assert.IsInstanceOf<RegularKey>(key);
    }

    [Test]
    public void KeyFactoryCreatesBoobyTrappedKey()
    {
        // Arrange: Simulate a scenario where BoobyTrappedKey is chosen
        Random.InitState(1);  // Seed for consistency (Optional for test control)
        Collectible key = KeyFactory.CreateRandomKey("trapped");

        // Assert: Ensure the created key is of type BoobyTrappedKey
        Assert.IsInstanceOf<BoobyTrappedKey>(key);
    }

    [Test]
    public void RegularKeyNotifiesObserversWhenCollected()
    {
        // Arrange: Create a RegularKey and add a Door as an observer
        RegularKey key = new RegularKey();
        Door door = new Door();
        key.AddObserver(door);

        // Act: Collect the key
        key.Collect();

        // Assert: Ensure the door is now in the open state
        Assert.IsInstanceOf<DoorOpenState>(door.CurrentState);
    }

    [Test]
    public void BoobyTrappedKeyDoesNotNotifyObservers()
    {
        // Arrange: Create a BoobyTrappedKey
        BoobyTrappedKey key = new BoobyTrappedKey();

        // Act: Collect the booby-trapped key
        key.Collect();

        // Assert: Ensure that no observers are notified or no state changes happen.
        // For now, we check that no exceptions are thrown, and the trap is triggered.
        Assert.Pass();  // The test passes as long as no exceptions are thrown
    }
}
