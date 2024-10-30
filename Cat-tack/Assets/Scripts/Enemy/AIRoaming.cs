using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
public class AIRoaming : MonoBehaviour, IPlayerStateObserver
{
    public NavMeshAgent agent;
    public float roamingRadius = 10f;
    public float roamingInterval = 5f;
    private float roamingTimer;
    private bool alerted = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roamingTimer = roamingInterval;
        SetNewRoamingDestination();

        // Setting the AI entity as an observer of the Player
        Player player = FindObjectOfType<Player>();
        AIRoaming aiEntity = FindObjectOfType<AIRoaming>();

        player.AddObserver(aiEntity);
    }

    void Update()
    {
        if (!alerted)
        {
            roamingTimer -= Time.deltaTime;
            if (roamingTimer <= 0f)
            {
                SetNewRoamingDestination();
                roamingTimer = roamingInterval;
            }
        }
    }

    void SetNewRoamingDestination()
    {
        Vector3 randomDirection = Random.insideUnitSphere * roamingRadius;
        randomDirection += transform.position;
        NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, roamingRadius, NavMesh.AllAreas);
        agent.SetDestination(hit.position);
    }

    // Observer method: Called when the player enters the exposed state
    public void OnPlayerExposed(Vector3 playerPosition)
    {
        alerted = true;
        agent.SetDestination(playerPosition);
    }
}
