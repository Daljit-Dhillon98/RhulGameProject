using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ClothingLoader : MonoBehaviour
{
    public CharacterCustomisation characterCustomisation; // Reference to customization logic
    private GameObject[] shoePrefabs; // Array of shoe prefabs
    private int currentShoeIndex = 0; // Track the current shoe index
    public TMP_Text shoeNameText; // Reference to the Text UI element

    void Start()
    {
        // Load all shoe prefabs from the Resources/Shoes folder
        shoePrefabs = Resources.LoadAll<GameObject>("Shoes");
    }

    public void EquipCurrentShoe()
    {
        // Get the current shoe prefab name
        string currentShoeName = shoePrefabs[currentShoeIndex].name;
        shoeNameText.text = currentShoeName; // Update the UI Text
                                             
        // Clear any existing shoes in the ShoeSlot
        foreach (Transform child in characterCustomisation.shoeSlot.transform)
        {
            Destroy(child.gameObject);
        }

        // Get the current shoe prefab
        GameObject currentShoePrefab = shoePrefabs[currentShoeIndex];

        // Instantiate the new shoe under the ShoeSlot
        GameObject newShoe = Instantiate(currentShoePrefab, characterCustomisation.shoeSlot.transform);

        // Ensure it inherits the correct transform and alignment
        newShoe.transform.localPosition = Vector3.zero;
        newShoe.transform.localRotation = Quaternion.identity;
    }

    public void NextShoe()
    {
        // Increment the index and loop back if necessary
        currentShoeIndex = (currentShoeIndex + 1) % shoePrefabs.Length;
        EquipCurrentShoe();
    }

    public void PreviousShoe()
    {
        // Decrement the index and loop back if necessary
        currentShoeIndex = (currentShoeIndex - 1 + shoePrefabs.Length) % shoePrefabs.Length;
        EquipCurrentShoe();
    }
}
