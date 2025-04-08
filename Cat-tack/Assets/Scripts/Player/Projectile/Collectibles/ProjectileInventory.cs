using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ProjectileInventory : MonoBehaviour
{
    private Dictionary<string, int> projectileCounts = new Dictionary<string, int>();
    private List<string> availableProjectiles = new List<string> { "Rock", "GlassBottle" }; // Default types
    private int selectedProjectileIndex = 0;

    public GameObject projectileUI; // Drag and drop the "Projectiles" parent GameObject in the Inspector
    private Dictionary<string, GameObject> projectileUIElements = new Dictionary<string, GameObject>();

    public TextMeshProUGUI projectileCountText;


    void Start()
    {
        // Initialize projectile UI elements dynamically
        if (projectileUI != null)
        {
            foreach (Transform child in projectileUI.transform)
            {
                projectileUIElements[child.name] = child.gameObject;
            }
        }

        // Initialize projectile counts
        foreach (string projectile in availableProjectiles)
        {
            projectileCounts[projectile] = 0;
        }

        // Ensure the correct projectile UI is shown at the start
        UpdateUI(availableProjectiles[selectedProjectileIndex]);
    }

    void Update()
    {
        HandleProjectileSwitching();
    }

    // Called when the player picks up a projectile
    public void CollectProjectile(string projectileType)
    {
        if (projectileCounts.ContainsKey(projectileType))
        {
            projectileCounts[projectileType]++;
            UpdateUI(availableProjectiles[selectedProjectileIndex]);
        }
    }

    // Called when the player throws a projectile
    public bool UseProjectile()
    {
        string currentProjectile = availableProjectiles[selectedProjectileIndex];

        if (projectileCounts[currentProjectile] > 0)
        {
            projectileCounts[currentProjectile]--;
            UpdateUI(currentProjectile);
            return true;
        }
        return false; // Not enough projectiles
    }

    // Handles scrolling to switch projectiles
    private void HandleProjectileSwitching()
    {
        bool switched = false;

        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            selectedProjectileIndex = (selectedProjectileIndex + 1) % availableProjectiles.Count;
            switched = true;
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            selectedProjectileIndex = (selectedProjectileIndex - 1 + availableProjectiles.Count) % availableProjectiles.Count;
            switched = true;
        }

        // Update the UI when switching projectiles
        if (switched)
        {
            UpdateUI(availableProjectiles[selectedProjectileIndex]);
        }
    }

    // Dynamically updates UI visibility based on selected projectile
    private void UpdateUI(string active)
    {
        foreach (var entry in projectileUIElements)
        {
            bool isActive = entry.Key == active;
            entry.Value.SetActive(isActive);
            Debug.Log($"Setting {entry.Key} UI to {isActive}");
        }

        if (projectileCountText != null)
        {
            string current = availableProjectiles[selectedProjectileIndex];
            int count = projectileCounts[current];
            projectileCountText.text = $"{count}";
        }
    }

    public string GetSelectedProjectile()
    {
        return availableProjectiles[selectedProjectileIndex];
    }
}
