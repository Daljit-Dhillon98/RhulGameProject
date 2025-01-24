using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIRoaming : MonoBehaviour, IPlayerStateObserver
{
    public NavMeshAgent agent;
    public Transform playerTransform;  // Reference to the Player's Transform, set in Inspector
    public float roamingRadius = 10f;
    public float roamingInterval = 5f;
    public float chaseDistance = 15f;  // Distance to start chasing
    private float roamingTimer;
    private bool isChasingPlayer = false;
    private Player player;  // Reference to the player script to manage state
    private Animator animator;  // Reference to Animator component

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();  // Get the Animator component
        roamingTimer = roamingInterval;
        SetNewRoamingDestination();

        // Setting the AI entity as an observer of the Player
        player = FindObjectOfType<Player>();
        player.AddObserver(this);
    }

    void Update()
    {
        if (isChasingPlayer)
        {
            ChasePlayer();
        }
        else
        {
            Roam();
        }

        // Update the walking animation state based on movement
        animator.SetBool("isWalking", agent.velocity.magnitude > 0.1f);

        // Rotate AI to face movement direction
        RotateToFaceMovement();
    }

    void Roam()
    {
        roamingTimer -= Time.deltaTime;

        // Set a new roaming destination when the timer reaches zero
        if (roamingTimer <= 0f)
        {
            SetNewRoamingDestination();
            roamingTimer = roamingInterval;
        }
    }

    void SetNewRoamingDestination()
    {
        // Generate a random point within the roaming radius and set it as the AI's destination
        Vector3 randomDirection = Random.insideUnitSphere * roamingRadius;
        randomDirection += transform.position;
        NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamingRadius, NavMesh.AllAreas);
        agent.SetDestination(hit.position);
    }

    public void ChasePlayer()
    {
        // Move towards the player's position if within chase distance
        if (Vector3.Distance(transform.position, playerTransform.position) <= chaseDistance)
        {
            agent.SetDestination(playerTransform.position);
            return;
        }
        else
        {
            // Stop chasing and return to roaming when the player is out of range
            isChasingPlayer = false;
            SetNewRoamingDestination();
        }
    }

    void RotateToFaceMovement()
    {
        // Rotate to face the movement direction if the agent has velocity
        if (agent.velocity.magnitude > 0)
        {
            // Adjust for the rotation offset by 90 degrees on the Y-axis
            Quaternion targetRotation = Quaternion.LookRotation(agent.velocity.normalized) * Quaternion.Euler(0, 95, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f); // Smooth rotation
        }
    }

    // Observer method: Called when the player enters the exposed state
    public void OnPlayerExposed(Vector3 playerPosition)
    {
        isChasingPlayer = true;
        agent.SetDestination(playerPosition);  // Set destination to player's position when exposed
        return;
    }

    // Detect when the player enters the AI detection radius
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Set the player to the exposed state when detected
            player.SetState(new PlayerExposedState());
            Debug.Log("Player is exposed.");
        }
    }
}
