using System;
using System.Collections.Generic;
using UnityEngine;
public class Note : MonoBehaviour
{
    private static int currentIndex = 0;
    private SpriteRenderer symbolRenderer; // Reference to the Symbol's SpriteRenderer
    public static event Action<Sprite, Color> OnSpriteCreated;

    private void Awake()
    {
        // Deactivate the Note initially
        gameObject.SetActive(false);

        // Subscribe to the KeyFactory event
        KeyFactory.OnAllRegularKeysGenerated += InitializeNote;

        // Find the Symbol child and get its SpriteRenderer
        symbolRenderer = transform.Find("Symbol").GetComponent<SpriteRenderer>();
        if (symbolRenderer == null)
        {
            Debug.LogError("Symbol SpriteRenderer not found on Note object.");
        }
    }

    private void OnDestroy()
    {
        // Unsubscribe from the event to prevent memory leaks
        KeyFactory.OnAllRegularKeysGenerated -= InitializeNote;
    }

    private void InitializeNote()
    {
        // Activate the Note and assign its properties
        gameObject.SetActive(true);

        if (currentIndex < KeyFactory.GetRegularKeyCombinations().Count)
        {
            string combination = KeyFactory.GetRegularKeyCombinations()[currentIndex];
            currentIndex++;

            string[] parts = combination.Split('-');
            if (parts.Length == 2)
            {
                string symbol = parts[0];
                string color = parts[1];

                SetSymbolAndColor(symbol, color);

                // Trigger the event for every initialized note
                OnSpriteCreated?.Invoke(symbolRenderer.sprite, symbolRenderer.color);
            }
        }
        else
        {
            Debug.LogWarning("No more regular key combinations available for Note assignment.");
        }
    }

    private void SetSymbolAndColor(string symbol, string colorName)
    {
        if (symbolRenderer == null)
        {
            Debug.LogError("Symbol SpriteRenderer is not set.");
            return;
        }

        // Load and assign the sprite
        Sprite sprite = Resources.Load<Sprite>($"Symbols/{symbol}");
        if (sprite != null)
        {
            symbolRenderer.sprite = sprite;
        }
        else
        {
            Debug.LogError($"Symbol sprite '{symbol}' not found in Resources/Symbols/");
        }

        // Assign the color
        symbolRenderer.color = ParseColor(colorName);
    }

    private Color ParseColor(string colorName)
    {
        switch (colorName.ToLower())
        {
            case "red": return Color.red;
            case "blue": return Color.blue;
            case "green": return Color.green;
            case "yellow": return Color.yellow;
            default:
                Debug.LogWarning($"Unknown color '{colorName}'. Defaulting to white.");
                return Color.white;
        }
    }

    public SpriteRenderer GetSymbolRenderer()
    {
        return symbolRenderer;
    }
}

