using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomPhysics : MonoBehaviour
{
    [Header("General Settings")]
    public float gravity = -9.81f;
    public LayerMask groundLayer;
    public float groundCheckDistance = 0.2f;

    [Header("Step Settings")]
    public float stepHeight = 0.3f;
    public float stepForwardDistance = 0.5f;
    public int stepRays = 3;

    [Header("Anti-Slide Settings")]
    public float antiSlideStrength = 0.05f;

    private Vector3 velocity;
    private bool isGrounded;
    private bool lockY = false;
    private Vector3 lastMoveDir = Vector3.zero;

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
        velocity.x = move.x;
        velocity.z = move.z;

        if (direction.magnitude > 0.01f)
        {
            lockY = false;
            lastMoveDir = direction.normalized;
            TryStep(direction.normalized);
        }

        playerTransform.position += new Vector3(velocity.x, 0, velocity.z) * Time.deltaTime;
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
            velocity.y = 0f;
        }
        else if (!lockY)
        {
            velocity.y += gravity * Time.deltaTime;
        }

        if (!lockY)
        {
            playerTransform.position += new Vector3(0, velocity.y, 0) * Time.deltaTime;
        }
    }

    private void CheckGround()
    {
        isGrounded = Physics.Raycast(playerTransform.position, Vector3.down, groundCheckDistance, groundLayer);
    }

    private void TryStep(Vector3 moveDir)
    {
        Vector3 origin = playerTransform.position + Vector3.up * 0.05f;
        float[] rayOffsets = new float[] { 0f, -0.2f, 0.2f };

        foreach (float offset in rayOffsets)
        {
            Vector3 rayOrigin = origin + Vector3.Cross(Vector3.up, moveDir) * offset;

            if (Physics.Raycast(rayOrigin, moveDir, out RaycastHit hit, stepForwardDistance, groundLayer))
            {
                Vector3 stepUpOrigin = new Vector3(hit.point.x, hit.point.y + stepHeight + 0.01f, hit.point.z);

                if (Physics.Raycast(stepUpOrigin, Vector3.down, out RaycastHit stepHit, stepHeight + 0.1f, groundLayer))
                {
                    float stepY = stepHit.point.y;
                    float playerY = playerTransform.position.y;

                    if (stepY > playerY && stepY - playerY <= stepHeight)
                    {
                        playerTransform.position = new Vector3(playerTransform.position.x, stepY, playerTransform.position.z);
                        lockY = true;
                        return;
                    }
                }
            }
        }
    }

    public void OnInputStopped()
    {
        if (lockY)
        {
            Stop();
            Vector3 newPos = new Vector3(
                playerTransform.position.x,
                playerTransform.position.y,
                playerTransform.position.z
            );

            playerTransform.position = newPos;
        }
    }

    public void Stop()
    {
        velocity = Vector3.zero;
    }

    public Vector3 GetVelocity()
    {
        return velocity;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = lockY ? Color.cyan : (isGrounded ? Color.green : Color.red);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
