using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoteCollection : MonoBehaviour
{
    public IPlayerInput input;
    private bool playerIsNear = false;
    private Note note;

    private void Awake()
    {
        note = GetComponent<Note>();
        if (note == null)
        {
            Debug.LogError("Note component not found on NoteCollection object.");
            return;
        }

        // Activate immediately and set up the note logic
        gameObject.SetActive(true);
    }

    private void Update()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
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
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
        }
    }
}

