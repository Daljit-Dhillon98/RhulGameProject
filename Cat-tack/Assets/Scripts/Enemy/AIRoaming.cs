using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIRoaming : MonoBehaviour, IPlayerStateObserver
{
    private NavMeshAgent agent;
    private Vector3 roamingTarget;
    private bool isChasingPlayer = false;
    private bool isInvestigatingProjectile = false;
    private Animator animator;
    public float rotationSpeed = 5f;
    private bool isWaiting = false; // Prevents immediate movement after reaching the projectile

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        SetNewRoamingTarget(); // Start with a roaming target
    }

    void OnEnable()
    {
        // Subscribe to player exposure event
        Player player = FindObjectOfType<Player>(); // Find player reference
        if (player != null)
        {
            player.AddObserver(this);
        }

        // Subscribe to projectile impact event
        CustomProjectile.OnProjectileHit += MoveToProjectileImpact;
    }

    void OnDisable()
    {
        // Unsubscribe from player exposure and projectile impact events
        Player player = FindObjectOfType<Player>();
        if (player != null)
        {
            player.AddObserver(this);
        }

        CustomProjectile.OnProjectileHit -= MoveToProjectileImpact;
    }

    void Update()
    {
        bool isMoving = agent.velocity.magnitude > 0.1f;
        animator.SetBool("isWalking", isMoving);

        if (isMoving)
        {
            RotateTowardsMovementDirection();
        }

        if (isChasingPlayer)
        {
            // If chasing, keep moving to the player's position
            agent.SetDestination(FindObjectOfType<Player>().transform.position);
        }
        else if (isInvestigatingProjectile && !agent.pathPending && agent.remainingDistance < 0.5f && !isWaiting)
        {
            // AI waits before resuming roaming after investigating projectile
            StartCoroutine(WaitBeforeRoaming());
        }
        else if (!isInvestigatingProjectile && !isChasingPlayer && agent.remainingDistance < 0.5f && !isWaiting)
        {
            // Continue roaming when not investigating or chasing
            SetNewRoamingTarget();
        }
    }

    public void OnPlayerExposed(Vector3 playerPosition)
    {
        isChasingPlayer = true;
        isInvestigatingProjectile = false; // Chase takes priority over projectiles
        agent.SetDestination(playerPosition);
    }

    private void MoveToProjectileImpact(Vector3 impactPosition)
    {
        if (!isChasingPlayer) // Only investigate if not chasing player
        {
            Debug.Log($"AI investigating projectile impact at {impactPosition}");
            isInvestigatingProjectile = true;
            agent.SetDestination(impactPosition);
        }
    }

    private void SetNewRoamingTarget()
    {
        Vector3 randomDirection = Random.insideUnitSphere * 10f; // Random roaming radius
        randomDirection += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(randomDirection, out hit, 10f, NavMesh.AllAreas))
        {
            roamingTarget = hit.position;
            agent.SetDestination(roamingTarget);
        }
    }

    // Smoothly rotates AI to face its movement direction
    private void RotateTowardsMovementDirection()
    {
        Vector3 moveDirection = agent.velocity.normalized;
        if (moveDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            targetRotation *= Quaternion.Euler(0, 110, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    private IEnumerator WaitBeforeRoaming()
    {
        isWaiting = true;
        float waitTime = Random.Range(2f, 4f); // Waits between 2-4 seconds
        Debug.Log($"AI waiting for {waitTime} seconds before resuming roaming.");
        yield return new WaitForSeconds(waitTime);
        isInvestigatingProjectile = false;
        SetNewRoamingTarget();
        isWaiting = false;
    }
}
