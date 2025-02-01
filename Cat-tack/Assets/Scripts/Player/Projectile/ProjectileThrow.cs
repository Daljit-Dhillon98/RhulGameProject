using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProjectileThrow : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform launchPoint;
    public float throwStrength = 15f;
    public TrajectoryVisualiser trajectoryVisualiser;

    private bool isAiming = false;
    private Vector3 throwDirection;
    private GameObject currentProjectile;

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Start aiming
        {
            isAiming = true;
        }

        if (isAiming)
        {
            throwDirection = GetAimDirection();
            trajectoryVisualiser.CalculateTrajectory(launchPoint.position, throwDirection * throwStrength);
        }

        if (Input.GetMouseButtonUp(0) && isAiming) // Release throw
        {
            LaunchProjectile();
            isAiming = false;
            trajectoryVisualiser.HideTrajectory(); // Hide after throwing
        }

        if (Input.GetMouseButtonDown(1)) // Cancel throw
        {
            isAiming = false;
            trajectoryVisualiser.HideTrajectory(); // Hide after cancelling
        }
    }

    private Vector3 GetAimDirection()
    {
        Vector3 mousePosition = Input.mousePosition;
        mousePosition.z = 10f; // Adjust depth
        Vector3 worldPoint = Camera.main.ScreenToWorldPoint(mousePosition);
        return (worldPoint - launchPoint.position).normalized;
    }

    private void LaunchProjectile()
    {
        currentProjectile = Instantiate(projectilePrefab, launchPoint.position, Quaternion.identity);
        currentProjectile.AddComponent<CustomProjectile>().Initialize(throwDirection * throwStrength);
    }
}
