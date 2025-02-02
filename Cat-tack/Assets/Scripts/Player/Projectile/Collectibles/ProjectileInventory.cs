using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileInventory : MonoBehaviour
{
    private Dictionary<string, int> projectileCounts = new Dictionary<string, int>();
    private List<string> availableProjectiles = new List<string> { "Rock", "GlassBottle" }; // Default types
    private int selectedProjectileIndex = 0;

    void Start()
    {
        // Initialize projectile counts
        foreach (string projectile in availableProjectiles)
        {
            projectileCounts[projectile] = 0;
        }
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
        }
    }

    // Called when the player throws a projectile
    public bool UseProjectile()
    {
        string currentProjectile = availableProjectiles[selectedProjectileIndex];

        if (projectileCounts[currentProjectile] > 0)
        {
            projectileCounts[currentProjectile]--;
            return true;
        }
        return false; // Not enough projectiles
    }

    // Handles scrolling to switch projectiles
    private void HandleProjectileSwitching()
    {
        if (Input.GetAxis("Mouse ScrollWheel") > 0f)
        {
            selectedProjectileIndex = (selectedProjectileIndex + 1) % availableProjectiles.Count;
        }
        else if (Input.GetAxis("Mouse ScrollWheel") < 0f)
        {
            selectedProjectileIndex = (selectedProjectileIndex - 1 + availableProjectiles.Count) % availableProjectiles.Count;
        }
    }

    public string GetSelectedProjectile()
    {
        return availableProjectiles[selectedProjectileIndex];
    }
}

