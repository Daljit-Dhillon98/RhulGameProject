using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ClothingLoader : MonoBehaviour
{
    public CharacterCustomisation characterCustomisation; // Reference to customization logic
    public CustomisationManager customisationManager; // Reference to save customisation choices

    // Shoes customization
    private GameObject[] shoePrefabs; // Array of shoe prefabs
    private int currentShoeIndex = 0; // Track the current shoe index
    public TMP_Text shoeNameText; // Reference to the Text UI element for shoe names

    // Shoulders customization
    private GameObject[] shoulderPrefabs; // Array of shoulder prefabs
    private int currentShoulderIndex = 0; // Track the current shoulder index
    public TMP_Text shoulderNameText; // Reference to the Text UI element for shoulder names

    void Start()
    {
        // Load all shoe prefabs from the Resources/Shoes folder
        shoePrefabs = Resources.LoadAll<GameObject>("Shoes");

        // Load all shoulder prefabs from the Resources/Shoulders folder
        shoulderPrefabs = Resources.LoadAll<GameObject>("Shoulders");
    }

    // Equip the current shoe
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

    public void SelectShoe()
    {
        // Selects shoe to be written to fiile
        GameObject selectedShoe = shoePrefabs[currentShoeIndex];
        customisationManager.SetSelectedShoe(selectedShoe);
    }

    // Equip the current shoulder
    public void EquipCurrentShoulder()
    {
        // Get the current shoulder prefab name
        string currentShoulderName = shoulderPrefabs[currentShoulderIndex].name;
        shoulderNameText.text = currentShoulderName; // Update the UI Text

        // Clear any existing shoulders in the ShoulderSlot
        foreach (Transform child in characterCustomisation.shoulderSlot.transform)
        {
            Destroy(child.gameObject);
        }

        // Get the current shoulder prefab
        GameObject currentShoulderPrefab = shoulderPrefabs[currentShoulderIndex];

        // Instantiate the new shoulder under the ShoulderSlot
        GameObject newShoulder = Instantiate(currentShoulderPrefab, characterCustomisation.shoulderSlot.transform);

        // Ensure it inherits the correct transform and alignment
        newShoulder.transform.localPosition = Vector3.zero;
        newShoulder.transform.localRotation = Quaternion.identity;
    }

    public void NextShoulder()
    {
        // Increment the index and loop back if necessary
        currentShoulderIndex = (currentShoulderIndex + 1) % shoulderPrefabs.Length;
        EquipCurrentShoulder();
    }

    public void PreviousShoulder()
    {
        // Decrement the index and loop back if necessary
        currentShoulderIndex = (currentShoulderIndex - 1 + shoulderPrefabs.Length) % shoulderPrefabs.Length;
        EquipCurrentShoulder();
    }

    public void SelectShoulder()
    {
        // Selects shoulder to be written to fiile
        GameObject selectedShoulder = shoulderPrefabs[currentShoulderIndex];
        customisationManager.SetSelectedShoulder(selectedShoulder);
    }
}
