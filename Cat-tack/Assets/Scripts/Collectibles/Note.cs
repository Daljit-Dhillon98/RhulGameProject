using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Note : MonoBehaviour
{
    public string Symbol { get; private set; }
    public string Colour { get; private set; }

    private static int _currentIndex = 0; // Tracks the index of the next pair to assign

    private void Awake()
    {
        // Check if there are enough combinations in the regularKeyCombinations list
        if (_currentIndex < KeyFactory.GetRegularKeyCombinations().Count)
        {
            // Retrieve the combination at the current index
            string combination = KeyFactory.GetRegularKeyCombinations()[_currentIndex];
            _currentIndex++; // Increment the index for the next note

            // Split the combination into symbol and colour
            string[] parts = combination.Split('-');
            if (parts.Length == 2)
            {
                Symbol = parts[0];
                Colour = parts[1];
            }
        }
        else
        {
            Debug.LogWarning("No more regular key combinations available for Note assignment!");
        }
    }
}

