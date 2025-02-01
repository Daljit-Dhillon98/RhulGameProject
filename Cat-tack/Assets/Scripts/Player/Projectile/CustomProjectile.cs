using System.Collections;
using System.Collections.Generic;
using System;
using UnityEngine;

public class CustomProjectile : MonoBehaviour
{
    private Vector3 velocity;
    private float gravity = -9.81f;

    public static event Action<Vector3> OnProjectileHit; // Event to notify AI

    public void Initialize(Vector3 initialVelocity)
    {
        velocity = initialVelocity;
    }

    void FixedUpdate()
    {
        velocity.y += gravity * Time.fixedDeltaTime; // Apply gravity
        transform.position += velocity * Time.fixedDeltaTime; // Move projectile

        // Check for impact
        if (Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, velocity.magnitude * Time.fixedDeltaTime))
        {
            transform.position = hit.point; // Snap to impact point

            // Notify AI before destroying
            OnProjectileHit?.Invoke(hit.point);

            Destroy(gameObject);
        }
    }
}

