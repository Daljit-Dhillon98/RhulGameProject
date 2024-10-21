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
        this.keyAssigner.SetType("reg");
        keyAssigner.Start();  // Call Start() to assign the key

        // Act: Check if the assigned key is of type RegularKey
        var assignedKey = keyAssigner.GetAssignedKey();

        // Assert: The assigned key should be a RegularKey
        Assert.IsInstanceOf<RegularKey>(assignedKey);
    }

    [Test]
    public void ObjectIsAssignedBoobyTrappedKey()
    {
        this.keyAssigner.SetType("trapped");
        keyAssigner.Start(); // Call Start() to assign the key

        // Act: Check if the assigned key is of type BoobyTrappedKey
        var assignedKey = keyAssigner.GetAssignedKey();

        // Assert: The assigned key should be a BoobyTrappedKey
        Assert.IsInstanceOf<BoobyTrappedKey>(assignedKey);
    }

    [TearDown]
    public void Teardown()
    {
        Object.DestroyImmediate(keyObject);
    }
}
