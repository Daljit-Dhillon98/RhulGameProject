using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RandomKeyAssigner : MonoBehaviour
{
    public IPlayerInput input;
    public GameObject AudioManager;  // Reference to the empty GameObject that holds the AudioSources
    private TextMeshProUGUI keyInfoText;
    private TextMeshProUGUI actionText;

    private AudioSource keySound;
    private Collectible assignedKey;
    private bool playerIsNear = false;  // Track if the player is near the key
    private string type = "normal";
    private string audioType;

    private SpriteRenderer paperSymbolRenderer; // Renderer for the paper's symbol
    private GameObject paperObject; // Reference to the paper child object
    public Score score; // Score class attached through inspector
    private Animator playerAnim; // Reference to the player's Animator


    public void Start()
    {
        AudioManager = GameObject.Find("AudioManager");

        // Assign a random key type to this object
        assignedKey = KeyFactory.CreateRandomKey();

        // Try to find the door GameObject in the scene
        GameObject doorObject = GameObject.Find("Door");
        Door door = doorObject.GetComponent<Door>();

        // Try to find the player character in the scene
        GameObject playerObj = GameObject.Find("Player");
        Player pstates = playerObj.GetComponent<Player>();
        playerAnim = playerObj.GetComponent<Animator>();

        GameObject canvas = GameObject.Find("MainCamera/Canvas");
        if (canvas != null)
        {
            Transform descriptionTransform = canvas.transform.Find("Description");
            if (descriptionTransform != null)
            {
                keyInfoText = descriptionTransform.GetComponent<TextMeshProUGUI>();
            }

            Transform actionTransform = canvas.transform.Find("Action");
            if (actionTransform != null)
            {
                actionText = actionTransform.GetComponent<TextMeshProUGUI>();
            }
        }

        score = FindObjectOfType<Score>();

        if (assignedKey is RegularKey regularKey)
        {
            this.audioType = "r";
            LoadAudio();
            regularKey.AddObserver(door);
            Debug.Log("Added door as observer to RegularKey");
            regularKey.SetAudio(keySound);
            Debug.Log("Added sound to RegularKey");

            // Instantiate and set up the visual representation for the regular key
            SetUpRegularKeyVisual(regularKey);
        }

        if (assignedKey is BoobyTrappedKey trappedKey)
        {
            this.audioType = "t";
            LoadAudio();
            trappedKey.AddObserver(pstates);
            Debug.Log("Added player as observer to TrappedKey");
            trappedKey.SetAudio(keySound);
            trappedKey.SetScore(score);
            Debug.Log("Added sound to TrappedKey");
        }

        // Find the paper child and its Symbol Renderer
        paperObject = transform.Find("Paper").gameObject;
        paperSymbolRenderer = paperObject.transform.Find("Symbol").GetComponent<SpriteRenderer>();
        if (paperSymbolRenderer == null)
        {
            Debug.LogError("Paper Symbol Renderer not found!");
            return;
        }

        // Update the paper's visual representation
        UpdatePaperDisplay();
    }

    // Allows test audio to be set/observed
    public void SetKeySound(AudioSource keySound)
    {
        this.keySound = keySound;
    }

    // Allows the audio file associated with the object to be manipulated
    public void LoadAudio()
    {
        if (this.type == "normal")
        {
            if (this.audioType == "r")
            {
                // Retrieve the AudioSources from the AudioManager GameObject
                this.keySound = AudioManager.transform.Find("RegularKeyAudioSource").GetComponent<AudioSource>();
            }
            else
            {
                // Retrieve the AudioSources from the AudioManager GameObject
                this.keySound = AudioManager.transform.Find("TrappedKeyAudioSource").GetComponent<AudioSource>();
            }
        }
    }

    // This method allows the correct versions of LoadAudio to run (namely for testing)
    public void SetAudioType(string audioType)
    {
        this.audioType = audioType;
    }

    // This method allows different versions of the class to run; testing/real versions
    public void SetType(string type)
    {
        this.type = type;
    }

    // This method allows testing to get the assigned key
    public Collectible GetAssignedKey()
    {
        return assignedKey;
    }

    // This method is responsible for setting player proximity
    public void SetPlayerNear(bool isNear)
    {
        playerIsNear = isNear;
    }
    // Public method to check for key collection (can be called in tests)
    public void CheckForKeyCollection()
    {
        if (playerIsNear && Input.GetKeyDown(KeyCode.Space))
        {
            playerAnim.SetTrigger("Collect?");
            assignedKey.Collect();  // Trigger key collection when spacebar is pressed
            keyInfoText.text = $"";
            actionText.text = $"";
            // Pass the visual data to the UI
            if (assignedKey is RegularKey regularKey)
            {
                ApplyToUI(paperSymbolRenderer.sprite, paperSymbolRenderer.color);
            }
            Destroy(gameObject);  // Destroys the GameObject to which this script is attached
        }
    }

    // Update calls CheckForKeyCollection during gameplay
    void Update()
    {
        CheckForKeyCollection();
    }

    // Detect when the player enters the key's trigger zone
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetPlayerNear(true);  // Player is near the key
            keyInfoText.text = $"Oh? A key!";
            actionText.text = $"Press 'Space' to pick up";
        }
    }

    // Detect when the player leaves the key's trigger zone
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            SetPlayerNear(false);  // Player is no longer near the key
            keyInfoText.text = $"";
            actionText.text = $"";
        }
    }

    private void SetUpRegularKeyVisual(RegularKey regularKey)
    {
        if (paperSymbolRenderer != null)
        {
            // Load the sprite based on the symbol
            Sprite sprite = Resources.Load<Sprite>($"Symbols/{regularKey.Symbol}");
            if (sprite != null)
            {
                paperSymbolRenderer.sprite = sprite;
            }
            else
            {
                Debug.LogError($"Symbol sprite '{regularKey.Symbol}' not found.");
            }

            // Assign the color
            paperSymbolRenderer.color = ParseColor(regularKey.Colour);
        }
        else
        {
            Debug.LogError("No SpriteRenderer found in RegularKey prefab.");
        }
    }
    private void ApplyToUI(Sprite sprite, Color color)
    {
        GameObject[] uiRenderers = GameObject.FindGameObjectsWithTag("uiKeyRenderer");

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

        Debug.LogWarning("All 'uiKeyRenderer' objects are already assigned.");
    }
    private Color ParseColor(string colorName)
    {
        switch (colorName.ToLower())
        {
            case "red": return Color.red;
            case "blue": return Color.blue;
            case "green": return Color.green;
            case "yellow": return Color.yellow;
            default:
                Debug.LogWarning($"Unknown color '{colorName}'. Defaulting to white.");
                return Color.white;
        }
    }

    private void UpdatePaperDisplay()
    {
        if (assignedKey != null)
        {
            // Load the symbol sprite using the key's symbol
            Sprite symbolSprite = Resources.Load<Sprite>($"Symbols/{assignedKey.Symbol}");
            if (symbolSprite != null)
            {
                paperSymbolRenderer.sprite = symbolSprite; // Set the sprite
                paperSymbolRenderer.color = ParseColor(assignedKey.Colour); // Set the color
            }
            else
            {
                Debug.LogWarning($"Symbol sprite '{assignedKey.Symbol}' not found.");
            }
        }
    }
}
