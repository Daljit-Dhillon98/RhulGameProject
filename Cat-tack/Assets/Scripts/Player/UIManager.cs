using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    public GameObject NoteUI;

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
    }

    public void ToggleNoteUI()
    {
        if (NoteUI != null)
        {
            NoteUI.SetActive(!NoteUI.activeSelf);
        }
    }
}
