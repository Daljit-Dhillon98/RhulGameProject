using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class CustomProjectile : MonoBehaviour
{
    private Vector3 velocity;
    private float gravity = -9.81f;
    private AudioSource audioSource;
    private Animator animator;
    private bool hasImpacted = false;
    private Vector3 impactPosition; // Store impact position

    public static event Action<Vector3> OnProjectileHit; // Event to notify AI

    public void Initialize(Vector3 initialVelocity)
    {
        velocity = initialVelocity;
        audioSource = GetComponent<AudioSource>(); // Find attached AudioSource
        animator = GetComponent<Animator>(); // Find attached Animator
    }

    void FixedUpdate()
    {
        if (hasImpacted) return; // Stop physics after impact

        velocity.y += gravity * Time.fixedDeltaTime; // Apply gravity
        transform.position += velocity * Time.fixedDeltaTime; // Move projectile

        // Check for impact
        if (Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, velocity.magnitude * Time.fixedDeltaTime))
        {
            impactPosition = hit.point; // Store the exact impact position
            transform.position = impactPosition; // Snap to impact position
            HandleImpact();
        }
    }

    private void HandleImpact()
    {
        if (hasImpacted) return;
        hasImpacted = true; // Prevent multiple triggers

        // Notify AI about the impact point
        OnProjectileHit?.Invoke(impactPosition);

        // Freeze Y position (prevents sinking into the ground)
        transform.position = new Vector3(transform.position.x, impactPosition.y, transform.position.z);

        // Play impact sound if available
        if (audioSource != null)
        {
            audioSource.Play();
        }

        // Trigger animation if Animator is found
        if (animator != null)
        {
            animator.SetBool("Break?", true);
        }

        // Wait for animation to finish before destroying the object
        StartCoroutine(DestroyAfterAnimation());
    }

    private IEnumerator DestroyAfterAnimation()
    {
        yield return new WaitForSeconds(30f / 60f); // Convert 30 frames to seconds
        Destroy(gameObject);
    }
}



