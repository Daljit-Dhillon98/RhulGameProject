using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ClothingLoader : MonoBehaviour
{
    public CharacterCustomisation characterCustomisation; // Reference to customization logic
    public CustomisationManager customisationManager; // Reference to save customisation choices

    // Shoes customization
    private List<GameObject> shoePrefabs = new List<GameObject>(); // List to store shoe prefabs
    private int currentShoeIndex = 0; // Track the current shoe index
    public TMP_Text shoeNameText; // Reference to the Text UI element for shoe names

    // Shoulders customization
    private List<GameObject> shoulderPrefabs = new List<GameObject>(); // List to store shoulder prefabs
    private int currentShoulderIndex = 0; // Track the current shoulder index
    public TMP_Text shoulderNameText; // Reference to the Text UI element for shoulder names

    private int playerHighScore; // Store player's high score

    void Start()
    {
        // Load player high score from PlayerPrefs
        playerHighScore = PlayerPrefs.GetInt("HighScore", 0);
        // Load all default and bonus prefabs
        LoadDefaultAndBonusPrefabs();
    }

    void LoadDefaultAndBonusPrefabs()
    {
        // Load default shoes and shoulders
        shoePrefabs.AddRange(Resources.LoadAll<GameObject>("Shoes"));
        shoulderPrefabs.AddRange(Resources.LoadAll<GameObject>("Shoulders"));

        // Load bonus shoes and shoulders based on player's high score
        LoadBonusPrefabs("Bonus/Shoes", shoePrefabs);
        LoadBonusPrefabs("Bonus/Shoulders", shoulderPrefabs);
    }

    void LoadBonusPrefabs(string path, List<GameObject> prefabList)
    {
        // Load all bonus prefabs from the specified path
        GameObject[] bonusPrefabs = Resources.LoadAll<GameObject>(path);

        foreach (GameObject prefab in bonusPrefabs)
        {
            // Extract the score requirement from the tag
            int scoreNeeded = ExtractScoreFromTag(prefab);

            // Add the prefab to the list if the player's high score is high enough
            if (playerHighScore >= scoreNeeded)
            {
                prefabList.Add(prefab);
                Debug.LogWarning($"Added to list");
            }
        }
    }

    int ExtractScoreFromTag(GameObject prefab)
    {
        // Try to parse the tag as an integer score
        if (int.TryParse(prefab.tag, out int score))
        {
            return score;
        }

        // Default to 0 if the tag is not a valid number
        Debug.LogWarning($"Invalid tag '{prefab.tag}' for prefab {prefab.name}. Defaulting to 0.");
        return 0;
    }

    // Equip the current shoe
    public void EquipCurrentShoe()
    {
        string currentShoeName = shoePrefabs[currentShoeIndex].name;
        shoeNameText.text = currentShoeName; // Update the UI Text

        foreach (Transform child in characterCustomisation.shoeSlot.transform)
        {
            Destroy(child.gameObject);
        }

        GameObject currentShoePrefab = shoePrefabs[currentShoeIndex];
        GameObject newShoe = Instantiate(currentShoePrefab, characterCustomisation.shoeSlot.transform);

        newShoe.transform.localPosition = Vector3.zero;
        newShoe.transform.localRotation = Quaternion.identity;
    }

    public void NextShoe()
    {
        currentShoeIndex = (currentShoeIndex + 1) % shoePrefabs.Count;
        EquipCurrentShoe();
    }

    public void PreviousShoe()
    {
        currentShoeIndex = (currentShoeIndex - 1 + shoePrefabs.Count) % shoePrefabs.Count;
        EquipCurrentShoe();
    }

    public void SelectShoe()
    {
        GameObject selectedShoe = shoePrefabs[currentShoeIndex];
        customisationManager.SetSelectedShoe(selectedShoe);
    }

    // Equip the current shoulder
    public void EquipCurrentShoulder()
    {
        string currentShoulderName = shoulderPrefabs[currentShoulderIndex].name;
        shoulderNameText.text = currentShoulderName; // Update the UI Text

        foreach (Transform child in characterCustomisation.shoulderSlot.transform)
        {
            Destroy(child.gameObject);
        }

        GameObject currentShoulderPrefab = shoulderPrefabs[currentShoulderIndex];
        GameObject newShoulder = Instantiate(currentShoulderPrefab, characterCustomisation.shoulderSlot.transform);

        newShoulder.transform.localPosition = Vector3.zero;
        newShoulder.transform.localRotation = Quaternion.identity;
    }

    public void NextShoulder()
    {
        currentShoulderIndex = (currentShoulderIndex + 1) % shoulderPrefabs.Count;
        EquipCurrentShoulder();
    }

    public void PreviousShoulder()
    {
        currentShoulderIndex = (currentShoulderIndex - 1 + shoulderPrefabs.Count) % shoulderPrefabs.Count;
        EquipCurrentShoulder();
    }

    public void SelectShoulder()
    {
        GameObject selectedShoulder = shoulderPrefabs[currentShoulderIndex];
        customisationManager.SetSelectedShoulder(selectedShoulder);
    }
}

