using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectilePickup : MonoBehaviour
{
    public string projectileType; // Set to "Rock" or "GlassBottle"

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ProjectileInventory inventory = other.GetComponent<ProjectileInventory>();
            if (inventory != null)
            {
                inventory.CollectProjectile(projectileType);
                Debug.Log($"Collected {projectileType}!");
                Destroy(gameObject);
            }
        }
    }
}

