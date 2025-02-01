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

    void FixedUpdate() // Use FixedUpdate for physics consistency
    {
        velocity.y += gravity * Time.fixedDeltaTime; // Apply gravity
        transform.position += velocity * Time.fixedDeltaTime; // Move projectile

        // Destroy if it collides with something
        if (Physics.Raycast(transform.position, velocity.normalized, out RaycastHit hit, velocity.magnitude * Time.fixedDeltaTime))
        {
            transform.position = hit.point;
            Destroy(gameObject);
        }
    }
}
