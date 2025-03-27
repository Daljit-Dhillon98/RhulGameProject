using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreCollectibleAssigner : MonoBehaviour
{
    public IPlayerInput input;
    public GameObject AudioManager;
    private AudioSource scoreSound;
    private ScoreCollectible assignedCollectible;
    private bool playerIsNear = false;
    private Animator playerAnim;
    private Score score;
    private string scoreColType;
    private TextMeshProUGUI infoText;
    private TextMeshProUGUI actionText;

    void Start()
    {
        assignedCollectible = new ScoreCollectible();
        playerAnim = GameObject.Find("Player").GetComponent<Animator>();
        score = FindObjectOfType<Score>();
        assignedCollectible.SetScore(score);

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

        AudioManager = GameObject.Find("AudioManager");
        if (AudioManager != null)
        {
            scoreSound = AudioManager.transform.Find("ScoreCollectibleAudioSource")?.GetComponent<AudioSource>();
            assignedCollectible.SetAudio(scoreSound);
        }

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
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            playerAnim.SetTrigger("Collect?");
            assignedCollectible.Collect();
            infoText.text = $"";
            actionText.text = $"";
            Destroy(gameObject); // Destroy the collectible object
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerIsNear = true;
            infoText.text = $"You found something valuable!";
            actionText.text = $"Press 'Space' to collect";
        }
    }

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
