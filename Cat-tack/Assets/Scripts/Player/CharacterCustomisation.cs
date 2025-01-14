using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomisation : MonoBehaviour
{
    public Transform shoeSlot;    // Parent Transform for shoes
    public Transform shoulderSlot; // Parent Transform for shoulders

    // Method to change shoes
    public void ChangeShoes(GameObject newShoePrefab)
    {
        // Clear any existing shoes in the ShoeSlot
        foreach (Transform child in shoeSlot)
        {
            Destroy(child.gameObject);
        }

        // Instantiate the new shoe prefab
        GameObject newShoe = Instantiate(newShoePrefab, shoeSlot);
        newShoe.transform.localPosition = Vector3.zero;
        newShoe.transform.localRotation = Quaternion.identity;
        newShoe.transform.localScale = Vector3.one;
    }

    // Method to change shoulders
    public void ChangeShoulders(GameObject newShoulderPrefab)
    {
        // Clear any existing shoulders in the ShoulderSlot
        foreach (Transform child in shoulderSlot)
        {
            Destroy(child.gameObject);
        }

        // Instantiate the new shoulder prefab
        GameObject newShoulders = Instantiate(newShoulderPrefab, shoulderSlot);
        newShoulders.transform.localPosition = Vector3.zero;
        newShoulders.transform.localRotation = Quaternion.identity;
        newShoulders.transform.localScale = Vector3.one;
    }
}
