using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterCustomisationLoader : MonoBehaviour
{
    public CharacterCustomisation characterCustomisation;

    void Start()
    {
        // Load the saved shoe and shoulder names or default to "Shoe" and "Shoulder"
        string savedShoeName = PlayerPrefs.GetString("SelectedShoe", "Shoe");
        string savedShoulderName = PlayerPrefs.GetString("SelectedShoulder", "Shoulder");

        // Load the shoe prefab from Resources
        GameObject shoePrefab = Resources.Load<GameObject>($"Shoes/{savedShoeName}");
        if (shoePrefab != null)
        {
            characterCustomisation.ChangeShoes(shoePrefab);
        }
        else
        {
            Debug.LogWarning($"Shoe prefab '{savedShoeName}' not found in Resources/Shoes.");
        }

        // Load the shoulder prefab from Resources
        GameObject shoulderPrefab = Resources.Load<GameObject>($"Shoulders/{savedShoulderName}");
        if (shoulderPrefab != null)
        {
            characterCustomisation.ChangeShoulders(shoulderPrefab);
        }
        else
        {
            Debug.LogWarning($"Shoulder prefab '{savedShoulderName}' not found in Resources/Shoulders.");
        }
    }
}
