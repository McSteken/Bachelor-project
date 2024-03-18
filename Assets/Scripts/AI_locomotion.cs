using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class AIlocomotion : MonoBehaviour
{
    NavMeshAgent agent;
    
    float[] distances;

    public GameObject[] towers;

    public GameObject enemy = null;

    public float collisionRadius = 1.0f;
    public LayerMask agentLayer;

    // Start is called before the first frame update
    void Start()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agent = GetComponent<NavMeshAgent>();
        distances = new float[towers.Length];

        agentLayer = LayerMask.GetMask("Agent");
        InvokeRepeating("CheckForCollisions", 0f, 0.1f); // Periodically check for collisions
    }

    // Update is called once per frame
    void Update()
    {
        // Calculates the manhattan distance between AI and towers
        for (int i = 0; i < towers.Length; i++) // TODO: Add so that the destination is not updated every frame, unecessary computations 
        {
            distances[i] = Mathf.Abs(transform.position.x - towers[i].transform.position.x) + Mathf.Abs(transform.position.z - towers[i].transform.position.z);
        }
        int minIndex = Array.IndexOf(distances, distances.Min());

        // Agent sets destination to closest tower
        agent.destination = towers[minIndex].transform.position;
    }

    void CheckForCollisions()
    {
        Collider[] hitCollider = Physics.OverlapSphere(transform.position, collisionRadius, agentLayer);

        // Check if there has been a collision
        if (hitCollider.Length != 0)
        {
            // Check if object is not colliding with itself
            if (hitCollider[0].gameObject != gameObject)
            {
                enemy = hitCollider[0].gameObject;
                Debug.Log("Collision");
                agent.isStopped = true;
            }
        }
        else
        {
            agent.isStopped = false;
        }
        
    }
}
