using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject NoteUI;
    public Vector3 onScreenPosition; // Position where the NoteUI should be visible
    public Vector3 offScreenPosition; // Position where the NoteUI is hidden

    private RectTransform noteUIRectTransform;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        // Get the RectTransform of the NoteUI
        if (NoteUI != null)
        {
            noteUIRectTransform = NoteUI.GetComponent<RectTransform>();
            if (noteUIRectTransform == null)
            {
                Debug.LogError("NoteUI does not have a RectTransform component.");
            }
        }
        else
        {
            Debug.LogError("NoteUI is not assigned in UIManager.");
        }
    }

    public void ToggleNoteUI()
    {
        if (noteUIRectTransform != null)
        {
            // Check if the NoteUI is on-screen or off-screen and toggle
            if (noteUIRectTransform.localPosition == onScreenPosition)
            {
                noteUIRectTransform.localPosition = offScreenPosition;
            }
            else
            {
                noteUIRectTransform.localPosition = onScreenPosition;
            }
        }
    }

    public void ShowNoteUI()
    {
        if (noteUIRectTransform != null)
        {
            noteUIRectTransform.localPosition = onScreenPosition;
        }
    }

    public void HideNoteUI()
    {
        if (noteUIRectTransform != null)
        {
            noteUIRectTransform.localPosition = offScreenPosition;
        }
    }
}

