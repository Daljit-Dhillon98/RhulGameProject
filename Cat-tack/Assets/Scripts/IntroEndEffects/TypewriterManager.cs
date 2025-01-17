using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TypewriterManager : MonoBehaviour
{
    public static TypewriterManager Instance; // Singleton for easy access
    public List<TypewriterEffect> typewriterEffects; // List of all TypewriterEffect components
    private int currentIndex = 0; // Tracks the current TypewriterEffect being displayed

    private void Awake()
    {
        // Singleton pattern to ensure only one instance exists
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void StartTyping()
    {
        if (typewriterEffects == null || typewriterEffects.Count == 0)
        {
            Debug.LogError("No TypewriterEffect components assigned to TypewriterManager.");
            return;
        }

        // Start the first TypewriterEffect
        currentIndex = 0; // Reset the index in case of re-triggering
        StartCoroutine(StartSequentialTyping());
    }

    private IEnumerator StartSequentialTyping()
    {
        while (currentIndex < typewriterEffects.Count)
        {
            TypewriterEffect currentEffect = typewriterEffects[currentIndex];
            if (currentEffect != null)
            {
                yield return currentEffect.PlayTypewriterEffect(); // Wait for the current effect to complete
            }
            currentIndex++;
        }

        Debug.Log("All TypewriterEffects have been completed.");
    }
}
