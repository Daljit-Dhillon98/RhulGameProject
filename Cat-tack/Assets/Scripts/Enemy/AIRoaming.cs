using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class AIRoaming : MonoBehaviour
{
    public NavMeshAgent agent;
    public float roamingRadius = 10f;
    public float roamingInterval = 5f;
    private float roamingTimer;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        roamingTimer = roamingInterval;
        SetNewRoamingDestination();
    }

    void Update()
    {
        roamingTimer -= Time.deltaTime;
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
}
