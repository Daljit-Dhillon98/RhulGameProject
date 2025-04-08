using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreCollectibleAssigner : MonoBehaviour
{
    public IPlayerInput input; // Optional input abstraction, currently unused
    public GameObject AudioManager; // Reference to global audio system

    private AudioSource scoreSound; // Sound to play on collection
    private ScoreCollectible assignedCollectible; // Logic container for this collectible
    private bool playerIsNear = false; // Tracks if player is within trigger range
    private Animator playerAnim; // Player animation controller
    private Score score; // Reference to Score system
    private string scoreColType; // Type of this collectible ("Common", "Rare", "Ultra")

    // UI references
    private TextMeshProUGUI infoText;
    private TextMeshProUGUI actionText;

    void Start()
    {
        // Create a new logic object and configure references
        assignedCollectible = new ScoreCollectible();
        playerAnim = GameObject.Find("Player").GetComponent<Animator>();
        score = FindObjectOfType<Score>();
        assignedCollectible.SetScore(score);

        // Determine collectible type based on GameObject tag
        switch (gameObject.tag) {
            case ("Rare"):
                this.scoreColType = "Rare";
                break;
            case ("Ultra"):
                this.scoreColType = "Ultra";
                break;
            default:
                this.scoreColType = "Common";
                break;
        }
        assignedCollectible.SetScoreType(scoreColType);

        // Load the score sound from the AudioManager
        AudioManager = GameObject.Find("AudioManager");
        if (AudioManager != null)
        {
            scoreSound = AudioManager.transform.Find("ScoreCollectibleAudioSource")?.GetComponent<AudioSource>();
            assignedCollectible.SetAudio(scoreSound);
        }

        // Load reference to on-screen text UI
        GameObject canvas = GameObject.Find("Canvas");
        if (canvas != null)
        {
            Transform descriptionTransform = canvas.transform.Find("Description");
            if (descriptionTransform != null)
            {
                infoText = descriptionTransform.GetComponent<TextMeshProUGUI>();
            }

            Transform actionTransform = canvas.transform.Find("Action");
            if (actionTransform != null)
            {
                actionText = actionTransform.GetComponent<TextMeshProUGUI>();
            }
        }
    }

    void Update()
    {
        // When player is near and presses Space, collect the item
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            playerAnim.SetTrigger("Collect?");
            assignedCollectible.Collect();

            // Clear UI text
            infoText.text = $"";
            actionText.text = $"";
            Destroy(gameObject); // Destroy the collectible object
        }
    }

    // Trigger when player enters collectible's proximity
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            infoText.text = $"You found something valuable!";
            actionText.text = $"Press 'Space' to collect";
        }
    }

    // Trigger when player leaves collectible's proximity
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = false;
            infoText.text = $"";
            actionText.text = $"";
        }
    }
}
