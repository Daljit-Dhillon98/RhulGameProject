using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomisation : MonoBehaviour
{
    public Transform shoeSlot; // Parent Transform for shoes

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
    }
}
