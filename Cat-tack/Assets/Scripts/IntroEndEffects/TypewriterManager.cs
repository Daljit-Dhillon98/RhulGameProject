using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TypewriterManager : MonoBehaviour
{
    public static TypewriterManager Instance; // Singleton for easy access
    public List<TypewriterEffect> baseTypewriterEffects; // List of base TypewriterEffects
    public List<DynamicValueTypewriterEffect> dynamicTypewriterEffects; // List of dynamic TypewriterEffects
    private int baseIndex = 0; // Tracks current base typewriter effect
    private int dynamicIndex = 0; // Tracks current dynamic typewriter effect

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
        if ((baseTypewriterEffects == null || baseTypewriterEffects.Count == 0) &&
            (dynamicTypewriterEffects == null || dynamicTypewriterEffects.Count == 0))
        {
            Debug.LogError("No TypewriterEffects assigned to TypewriterManager.");
            return;
        }

        // Start alternating typing effects
        StartCoroutine(StartAlternatingTyping());
    }

    private IEnumerator StartAlternatingTyping()
    {
        while (baseIndex < baseTypewriterEffects.Count || dynamicIndex < dynamicTypewriterEffects.Count)
        {
            // Alternate between base and dynamic typewriter effects
            if (baseIndex < baseTypewriterEffects.Count)
            {
                TypewriterEffect baseEffect = baseTypewriterEffects[baseIndex];
                if (baseEffect != null)
                {
                    yield return baseEffect.PlayTypewriterEffect(); // Play base typewriter effect
                }
                baseIndex++;
            }

            if (dynamicIndex < dynamicTypewriterEffects.Count)
            {
                DynamicValueTypewriterEffect dynamicEffect = dynamicTypewriterEffects[dynamicIndex];
                if (dynamicEffect != null)
                {
                    yield return dynamicEffect.PlayTypewriterEffect(); // Play dynamic typewriter effect
                }
                dynamicIndex++;
            }
        }

        Debug.Log("All TypewriterEffects have been completed.");
    }
}
