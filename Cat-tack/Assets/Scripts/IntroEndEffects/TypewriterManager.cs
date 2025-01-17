using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TypewriterManager : MonoBehaviour
{
    public static TypewriterManager Instance; // Singleton for easy access
    public List<TypewriterEffect> staticTextEffects; // For static text
    public List<DynamicValueTypewriterEffect> dynamicValueEffects; // For dynamic values
    private int currentIndex = 0; // Tracks the current static effect
    private int dynamicIndex = 0; // Tracks the current dynamic effect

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

    public void StartTyping()
    {
        if ((staticTextEffects == null || staticTextEffects.Count == 0) &&
            (dynamicValueEffects == null || dynamicValueEffects.Count == 0))
        {
            Debug.LogError("No TypewriterEffect components assigned to TypewriterManager.");
            return;
        }

        // Start the sequence
        StartCoroutine(StartTypingSequence());
    }

    private IEnumerator StartTypingSequence()
    {
        // Handle static text first
        if (staticTextEffects != null && staticTextEffects.Count > 0)
        {
            foreach (var effect in staticTextEffects)
            {
                yield return effect.PlayTypewriterEffect();
            }
        }

        // Handle dynamic values next
        if (dynamicValueEffects != null && dynamicValueEffects.Count > 0)
        {
            foreach (var effect in dynamicValueEffects)
            {
                effect.StartTyping(); // Fetch and start typing the value
                yield return new WaitForSeconds(effect.typingSpeed * effect.textMeshPro.text.Length);
            }
        }

        Debug.Log("All TypewriterEffects (static and dynamic) have been completed.");
    }
}
