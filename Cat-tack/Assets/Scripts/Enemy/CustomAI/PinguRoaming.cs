using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PinguRoaming : MonoBehaviour, IPlayerStateObserver
{
    public Transform playerTransform;  // Reference to the Player's Transform, set in Inspector
    public float roamingRadius = 10f;
    public float roamingInterval = 5f;
    public float chaseDistance = 15f;  // Distance to start chasing

    private float roamingTimer;
    private bool isChasingPlayer = false;
    private Player player;  // Reference to the player script to manage state
    private Animator animator;  // Reference to Animator component

    private WalkableGraphGenerator graphGenerator;  // Reference to the walkable graph
    private Graph walkableGraph;
    private List<GraphNode> currentPath = new List<GraphNode>();
    private int currentPathIndex = 0;

    void Start()
    {
        // Find the WalkableGraphGenerator in the scene
        graphGenerator = FindObjectOfType<WalkableGraphGenerator>();
        if (graphGenerator != null)
        {
            walkableGraph = graphGenerator.walkableGraph;
        }
        else
        {
            Debug.LogError("WalkableGraphGenerator not found in the scene.");
            return;
        }

        animator = GetComponent<Animator>();  // Get the Animator component
        roamingTimer = roamingInterval;

        // Setting the AI entity as an observer of the Player
        player = FindObjectOfType<Player>();
        player.AddObserver(this);

        // Start roaming
        SetNewRoamingDestination();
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

        // Update the walking animation state based on whether there is a path to follow
        animator.SetBool("isWalking", currentPath.Count > 0);

        // Follow the current path
        FollowPath();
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
        if (walkableGraph == null || walkableGraph.nodes.Count == 0) return;

        // Find the closest node to the AI's current position
        GraphNode currentNode = walkableGraph.FindClosestNode(transform.position);

        // Choose a random node within the roaming radius
        GraphNode randomNode = null;
        float maxDistanceSquared = roamingRadius * roamingRadius;
        for (int i = 0; i < 10; i++) // Attempt up to 10 random nodes
        {
            GraphNode candidateNode = walkableGraph.nodes[Random.Range(0, walkableGraph.nodes.Count)];
            if (Vector3.SqrMagnitude(candidateNode.position - transform.position) <= maxDistanceSquared)
            {
                randomNode = candidateNode;
                break;
            }
        }

        if (randomNode == null) return; // No suitable node found

        // Calculate the path to the random node
        currentPath = AStarPathfinder.FindPath(currentNode, randomNode);
        currentPathIndex = 0;
    }

    public void ChasePlayer()
    {
        if (walkableGraph == null || walkableGraph.nodes.Count == 0) return;

        // Find the closest nodes to the AI and the player
        GraphNode currentNode = walkableGraph.FindClosestNode(transform.position);
        GraphNode playerNode = walkableGraph.FindClosestNode(playerTransform.position);

        // Calculate the path to the player's position
        currentPath = AStarPathfinder.FindPath(currentNode, playerNode);
        currentPathIndex = 0;

        // Stop chasing if the player is out of range
        if (Vector3.Distance(transform.position, playerTransform.position) > chaseDistance)
        {
            isChasingPlayer = false;
            SetNewRoamingDestination();
        }
    }

    void FollowPath()
    {
        if (currentPath == null || currentPathIndex >= currentPath.Count) return;

        // Move towards the current target node
        Vector3 targetPosition = currentPath[currentPathIndex].position;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * 2f); // Adjust speed as needed

        // If the AI is close enough to the current node, move to the next one
        if (Vector3.Distance(transform.position, targetPosition) < 0.1f)
        {
            currentPathIndex++;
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
