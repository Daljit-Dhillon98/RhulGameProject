using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileThrow : MonoBehaviour
{
    public Transform launchPoint;
    public float throwStrength = 15f;
    public ProjectileInventory inventory;
    public GameObject rockPrefab;
    public GameObject glassBottlePrefab;
    public TrajectoryVisualiser trajectoryVisualiser; // Reference to trajectory system

    private bool isAiming = false;
    private Vector3 throwDirection;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Start aiming
        {
            isAiming = true;
        }

        if (isAiming)
        {
            throwDirection = GetAimDirection();
            string selectedProjectile = inventory.GetSelectedProjectile();

            GameObject projectilePrefab = selectedProjectile == "Rock" ? rockPrefab : glassBottlePrefab;
            trajectoryVisualiser.CalculateTrajectory(launchPoint.position, throwDirection * throwStrength); // Ensure trajectory is shown
        }

        if (Input.GetMouseButtonUp(0) && isAiming) // Release throw
        {
            AttemptToThrow();
            isAiming = false;
            trajectoryVisualiser.HideTrajectory(); // Hide trajectory after throwing
        }

        if (Input.GetMouseButtonDown(1)) // Cancel throw
        {
            isAiming = false;
            trajectoryVisualiser.HideTrajectory(); // Hide trajectory when canceling
        }
    }

    private void AttemptToThrow()
    {
        string selectedProjectile = inventory.GetSelectedProjectile();

        if (inventory.UseProjectile()) // Check if the player has the selected projectile
        {
            GameObject projectilePrefab = selectedProjectile == "Rock" ? rockPrefab : glassBottlePrefab;
            GameObject projectile = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
            projectile.AddComponent<CustomProjectile>().Initialize(throwDirection * throwStrength);
        }
        else
        {
            Debug.Log("No more " + selectedProjectile + " left!");
        }
    }

    private Vector3 GetAimDirection()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10f; // Adjust depth
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(mousePosition);
        return (worldPoint - launchPoint.position).normalized;
    }
}

