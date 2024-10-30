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

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roamingTimer = roamingInterval;
        SetNewRoamingDestination();

        // Setting the AI entity as an observer of the Player
        player = FindObjectOfType<Player>();
        AIRoaming aiEntity = FindObjectOfType<AIRoaming>();

        player.AddObserver(aiEntity);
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
        Vector3 randomDirection = Random.insideUnitSphere * roamingRadius;
        randomDirection += transform.position;
        NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamingRadius, NavMesh.AllAreas);
        agent.SetDestination(hit.position);
    }

    void ChasePlayer()
    {
        if (Vector3.Distance(transform.position, playerTransform.position) <= chaseDistance)
        {
            agent.SetDestination(playerTransform.position);
        }
        else
        {
            // Stop chasing and return to roaming when the player is out of range
            isChasingPlayer = false;
            SetNewRoamingDestination();
        }
    }

    // Observer method: Called when the player enters the exposed state
    public void OnPlayerExposed(Vector3 playerPosition)
    {
        isChasingPlayer = true;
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
