using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomProjectile : MonoBehaviour
{
    private Vector3 velocity;
    private float gravity = -9.81f;

    public void Initialize(Vector3 initialVelocity)
    {
        velocity = initialVelocity;
    }

    void Update()
    {
        velocity.y += gravity * Time.deltaTime; // Apply gravity
        transform.position += velocity * Time.deltaTime; // Update position

        // Destroy if it collides with something (use a simple Raycast)
        if (Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, velocity.magnitude * Time.deltaTime))
        {
            transform.position = hit.point; // Snap to impact point
            Destroy(this.gameObject); // Destroy projectile on impact
        }
    }
}

