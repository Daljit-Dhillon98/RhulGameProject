using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomPhysics : MonoBehaviour
{
    public float gravity = -9.81f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    private Vector3 velocity;
    private bool isGrounded;

    private Transform playerTransform;

    void Awake()
    {
        playerTransform = transform;
    }

    void Update()
    {
        ApplyGravity();
    }

    public void Move(Vector3 direction, float speed)
    {
        Vector3 move = direction * speed;

        // Apply movement and preserve vertical velocity
        velocity.x = move.x;
        velocity.z = move.z;

        // Apply final movement
        playerTransform.position += velocity * Time.deltaTime;
    }

    public void Decelerate(float deceleration)
    {
        velocity.x = Mathf.Lerp(velocity.x, 0, deceleration * Time.deltaTime);
        velocity.z = Mathf.Lerp(velocity.z, 0, deceleration * Time.deltaTime);

        playerTransform.position += new Vector3(velocity.x, 0, velocity.z) * Time.deltaTime;
    }

    private void ApplyGravity()
    {
        CheckGround();

        if (isGrounded)
        {
            velocity.y = 0f;  // Keep player snapped to ground
            gravity = 0f;
        }
        else
        {
            gravity = -9.81f;
            velocity.y += gravity * Time.deltaTime;
        }

        // Apply vertical movement
        playerTransform.position += new Vector3(0, velocity.y, 0) * Time.deltaTime;
    }

    private void CheckGround()
    {
        // Basic raycast ground check
        isGrounded = Physics.Raycast(playerTransform.position, Vector3.down, groundCheckDistance, groundLayer);
    }

    public void Stop()
    {
        velocity = Vector3.zero;
    }

    public Vector3 GetVelocity()
    {
        return velocity;
    }
}

