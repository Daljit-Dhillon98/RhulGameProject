using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomisationManager : MonoBehaviour
{
    private GameObject selectedShoe;
    private GameObject selectedShoulder;

    public void SetSelectedShoe(GameObject shoe)
    {
        selectedShoe = shoe;
    }

    public void SetSelectedShoulder(GameObject shoulder)
    {
        selectedShoulder = shoulder;
    }

    public void SaveSelectedVariants()
    {
        if (selectedShoe != null && selectedShoulder != null)
        {
            // Save the names of the selected prefabs to PlayerPrefs
            PlayerPrefs.SetString("SelectedShoe", selectedShoe.name);
            PlayerPrefs.SetString("SelectedShoulder", selectedShoulder.name);
            PlayerPrefs.Save();
            Debug.Log("Customisation saved!");
        }
        else
        {
            Debug.LogWarning("Selected variants are not set!");
        }
    }
}
