using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NoteCollection : MonoBehaviour
{
    public IPlayerInput input;
    private bool playerIsNear = false;
    private Note note;
    private TextMeshProUGUI noteInfoText;
    private TextMeshProUGUI actionText;
    private Animator playerAnim; // Reference to the player's Animator

    private void Awake()
    {
        // Try to find the player character in the scene
        GameObject playerObj = GameObject.Find("Player");
        playerAnim = playerObj.GetComponent<Animator>();
        note = GetComponent<Note>();
        if (note == null)
        {
            Debug.LogError("Note component not found on NoteCollection object.");
            return;
        }

        // Activate immediately and set up the note logic
        gameObject.SetActive(true);

        GameObject canvas = GameObject.Find("MainCamera/Canvas");
        if (canvas != null)
        {
            Transform descriptionTransform = canvas.transform.Find("Description");
            if (descriptionTransform != null)
            {
                noteInfoText = descriptionTransform.GetComponent<TextMeshProUGUI>();
            }

            Transform actionTransform = canvas.transform.Find("Action");
            if (actionTransform != null)
            {
                actionText = actionTransform.GetComponent<TextMeshProUGUI>();
            }
        }
    }

    private void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            playerAnim.SetTrigger("Collect?");
            noteInfoText.text = $"";
            actionText.text = $"";
            CollectNote();
        }
    }

    private void CollectNote()
    {
        SpriteRenderer symbolRenderer = note.GetSymbolRenderer();

        if (symbolRenderer != null)
        {
            // Use the sprite and color from the note
            Sprite collectedSprite = symbolRenderer.sprite;
            Color collectedColor = symbolRenderer.color;

            // Apply the collected note's symbol and color to the UI
            ApplyToUI(collectedSprite, collectedColor);
        }

        // Destroy the collected note object
        Destroy(gameObject);
    }

    private void ApplyToUI(Sprite sprite, Color color)
    {
        GameObject[] uiRenderers = GameObject.FindGameObjectsWithTag("uiNoteRenderer");

        foreach (GameObject uiObject in uiRenderers)
        {
            UnityEngine.UI.Image uiImage = uiObject.GetComponent<UnityEngine.UI.Image>();

            if (uiImage != null && uiImage.sprite == null)
            {
                uiImage.sprite = sprite;
                uiImage.color = color;
                return; // Stop after assigning to the first available UI renderer
            }
        }

        Debug.LogWarning("All 'uiNoteRenderer' objects are already assigned.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            noteInfoText.text = $"Oh? A note!";
            actionText.text = $"Press 'Space' to pick up";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
            noteInfoText.text = $"";
            actionText.text = $"";
        }
    }
}

