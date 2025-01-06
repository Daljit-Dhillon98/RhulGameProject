using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrokenGlass : MonoBehaviour
{
    // Reference to the player object
    private Player player;
    // Reference to broken glass sfx
    private AudioSource audioSource;
    // Reference to the empty GameObject that holds the AudioSources
    public GameObject AudioManager;

    private void Start()
    {
        // Find the player in the scene
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("Player object not found in the scene.");
        }

        AudioManager = GameObject.Find("AudioManager");

        // Find the broken glass audio in the scene
        audioSource = AudioManager.transform.Find("BrokenGlassAudio").GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource not found on BrokenGlass object.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the broken glass path
        if (other.CompareTag("Player") && player != null)
        {
            // Plays the broken glass sfx
            audioSource.Play();
            // Transition the player to the exposed state
            player.SetState(new PlayerExposedState());

            // Optionally, add sound or visual effects here
            Debug.Log("Player walked on broken glass and is now exposed!");
        }
    }
}
