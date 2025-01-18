using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DynamicValueTypewriterEffect : MonoBehaviour
{
    public TextMeshProUGUI textMeshPro;
    public string playerPrefKey; // Key to fetch data from PlayerPrefs
    public float typingSpeed = 0.05f; // Time delay between each character
    private string displayFormat; // Format for the displayed text (e.g., "Symbol: {0}")
    private string dynamicText; // Final text to display (computed dynamically)

    private void Awake()
    {
        if (textMeshPro != null)
        {
            displayFormat = textMeshPro.text; // Store the initial format
            textMeshPro.text = ""; // Start with an empty text
        }
        LoadDynamic();
    }

    public void LoadDynamic()
    {
        // Fetch data from PlayerPrefs
        int value = PlayerPrefs.GetInt(playerPrefKey, 0);
        if (playerPrefKey == "Caught")
        {
            if (value == 1)
            {
                value = 300000;
                displayFormat = "YES, MINUS {0}";
            }
            else 
            {
                displayFormat = "NO: {0}";
            }
            
        }
        dynamicText = string.Format(displayFormat, value); // Populate the dynamic value into the format
    }

    public IEnumerator PlayTypewriterEffect()
    {
        if (textMeshPro == null || string.IsNullOrEmpty(dynamicText))
        {
            Debug.LogError("TextMeshPro component or text content is missing.");
            yield break;
        }

        textMeshPro.text = ""; // Clear the text before starting
        foreach (char c in dynamicText)
        {
            // Check for mouse input to skip the effect
            if (Input.GetMouseButton(0))
            {
                textMeshPro.text = dynamicText; // Immediately display the full text
                yield break; // Exit the coroutine early
            }

            textMeshPro.text += c; // Append each character
            yield return new WaitForSeconds(typingSpeed); // Wait before adding the next
        }
    }

}

