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

    // Flag to track if the player is on the broken glass
    private bool playerIsOnGlass = false;

    public Score score;

    private void Start()
    {
        // Find the player in the scene
        player = FindObjectOfType<Player>();
        if (player == null)
        {
            Debug.LogError("Player object not found in the scene.");
        }

        // Find the broken glass audio in the scene
        audioSource = AudioManager.transform.Find("BrokenGlassAudio").GetComponent<AudioSource>();
        if (audioSource == null)
        {
            Debug.LogError("AudioSource not found on BrokenGlass object.");
        }

        score = FindObjectOfType<Score>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // Check if the player entered the broken glass path
        if (other.CompareTag("Player") && player != null)
        {
            playerIsOnGlass = true;

            // Plays the broken glass sfx
            if (!audioSource.isPlaying)
            {
                audioSource.Play();
            }

            // Transition the player to the exposed state
            player.SetState(new PlayerExposedState());
            score.IncrementGlassWalked();
            Debug.Log("Player walked on broken glass and is now exposed!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the player left the broken glass path
        if (other.CompareTag("Player") && player != null)
        {
            playerIsOnGlass = false;

            // Stop the broken glass audio
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }

    private void Update()
    {
        if (playerIsOnGlass && player != null)
        {
            // Check if the player is stationary
            Rigidbody playerRb = player.GetComponent<Rigidbody>();
            if (playerRb != null)
            {
                if (playerRb.velocity.magnitude == 0f && audioSource.isPlaying)
                {
                    audioSource.Stop();
                }
                else if (playerRb.velocity.magnitude > 0f && !audioSource.isPlaying)
                {
                    audioSource.Play();
                }
            }
        }
    }
}

