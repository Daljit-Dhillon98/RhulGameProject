using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomPhysics : MonoBehaviour
{
    [Header("General Settings")]
    public float gravity = -9.81f;
    public float groundCheckDistance = 0.2f;

    [Header("Layer Settings")]
    public LayerMask groundLayer;
    public LayerMask stairsLayer;
    public LayerMask wallLayer;


    [Header("Step Settings")]
    public float stepHeight = 0.3f;
    public float stepForwardDistance = 0.5f;
    public int stepRays = 3;

    [Header("Anti-Slide Settings")]
    public float antiSlideStrength = 0.05f;

    // Movement and state tracking
    private Vector3 velocity;
    private bool isGrounded;
    private bool lockY = false; // Locks vertical movement when stepping
    private Vector3 lastMoveDir = Vector3.zero;

    // Wall detection thresholds
    public float wallHeightThreshold = 0.5f;
    public float bodyRadius = 0.3f;

    private Transform playerTransform;

    void Awake()
    {
        playerTransform = transform;
    }

    void Update()
    {
        ApplyGravity();
    }

    // Moves the player in the given direction, applying stair logic or blocking by walls.
    public void Move(Vector3 direction, float speed)
    {
        if (direction.magnitude > 0.01f)
        {
            if (BlockedByWall(direction, stepForwardDistance))
            {
                return;
            }

            lockY = false;
            lastMoveDir = direction.normalized;

            // Only move forward if we didn't step or stepped successfully
            bool stepped = TryStep(direction.normalized, speed);

            if (!stepped)
            {
                Vector3 move = direction * speed;
                velocity.x = move.x;
                velocity.z = move.z;

                playerTransform.position += new Vector3(velocity.x, 0, velocity.z) * Time.deltaTime;
            }
        }
    }


    // Checks if movement is blocked by a wall or an unclimbable stair.
    private bool BlockedByWall(Vector3 direction, float distance)
    {
        Vector3 origin = playerTransform.position + Vector3.up * 0.05f;

        if (Physics.Raycast(origin, direction, out RaycastHit hit, distance + bodyRadius))
        {
            GameObject hitObject = hit.collider.gameObject;

            // If it's a wall — immediately block
            if ((wallLayer.value & (1 << hitObject.layer)) != 0)
            {
                return true;
            }

            // If it's stairs, try to step — we’ll handle that in TryStep separately
            if ((stairsLayer.value & (1 << hitObject.layer)) != 0)
            {
                Vector3 stepCheckOrigin = hit.point + Vector3.up * wallHeightThreshold;

                if (Physics.Raycast(stepCheckOrigin, Vector3.down, out RaycastHit stepHit, wallHeightThreshold + 0.1f, stairsLayer))
                {
                    float stepY = stepHit.point.y;
                    float playerY = playerTransform.position.y;

                    if (stepY - playerY > stepHeight)
                    {
                        return true; // stair is too high to climb then treat as wall
                    }
                }
            }
        }

        return false;
    }

    // Applies horizontal deceleration to simulate friction/drag.
    public void Decelerate(float deceleration)
    {
        velocity.x = Mathf.Lerp(velocity.x, 0, deceleration * Time.deltaTime);
        velocity.z = Mathf.Lerp(velocity.z, 0, deceleration * Time.deltaTime);

        playerTransform.position += new Vector3(velocity.x, 0, velocity.z) * Time.deltaTime;
    }

    // Applies vertical gravity to the player if not grounded or mid-step.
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

    // Performs a raycast to check if the player is grounded.
    private void CheckGround()
    {
        isGrounded = Physics.Raycast(playerTransform.position, Vector3.down, groundCheckDistance, groundLayer);
    }

    // Attempts to step up onto stairs or nearby raised ground.
    private bool TryStep(Vector3 moveDir, float speed)
    {
        Vector3 origin = playerTransform.position + Vector3.up * 0.05f;
        float[] rayOffsets = new float[] { 0f, -0.2f, 0.2f };

        foreach (float offset in rayOffsets)
        {
            Vector3 rayOrigin = origin + Vector3.Cross(Vector3.up, moveDir) * offset;

            if (Physics.Raycast(rayOrigin, moveDir, out RaycastHit hit, stepForwardDistance, stairsLayer))
            {
                Vector3 stepUpOrigin = hit.point + moveDir * 0.05f + Vector3.up * (stepHeight + 0.01f);

                // Primary downward check (stair or ground top)
                if (Physics.Raycast(stepUpOrigin, Vector3.down, out RaycastHit stepHit, stepHeight + 0.2f, groundLayer | stairsLayer))
                {
                    float stepY = stepHit.point.y;
                    float playerY = playerTransform.position.y;

                    if (stepY > playerY && stepY - playerY <= stepHeight)
                    {
                        Vector3 stepForward = moveDir * speed * Time.deltaTime;
                        playerTransform.position = new Vector3(
                            playerTransform.position.x + stepForward.x,
                            stepY,
                            playerTransform.position.z + stepForward.z
                        );
                        lockY = true;
                        return true;
                    }
                }
                else
                {
                    // Fallback: look ahead and catch ground surface for final landing
                    Vector3 forwardStep = stepUpOrigin + moveDir * 0.2f;

                    if (Physics.Raycast(forwardStep, Vector3.down, out RaycastHit groundHit, stepHeight + 0.5f, groundLayer))
                    {
                        float groundY = groundHit.point.y + 0.5f;
                        Vector3 stepForward = moveDir * speed * Time.deltaTime;

                        playerTransform.position = new Vector3(
                            playerTransform.position.x + stepForward.x,
                            groundY,
                            playerTransform.position.z + stepForward.z
                        );
                        lockY = true;
                        Debug.Log("[TryStep] Fallback: Snapped to ground Y + 0.5f");
                        return true;
                    }
                }
            }
        }

        return false;
    }

    // Called when player stops moving to prevent vertical fall during stepping.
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

    // Resets all velocity values to zero.
    public void Stop()
    {
        velocity = Vector3.zero;
    }

    // Returns the current velocity vector.
    public Vector3 GetVelocity()
    {
        return velocity;
    }

    // Gizmo helper to visualize ground check in the Scene view.
    void OnDrawGizmosSelected()
    {
        Gizmos.color = lockY ? Color.cyan : (isGrounded ? Color.green : Color.red);
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundCheckDistance);
    }
}
