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
}
