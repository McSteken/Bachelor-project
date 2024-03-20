using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class AIlocomotion : MonoBehaviour
{
    NavMeshAgent agent;
    Rigidbody rb;

    private GameObject[] towers;
    private GameObject[] agents;

    public GameObject enemy = null;

    public float detectRange;
    public float attackRange;
    public float speed;

    // Start is called before the first frame update
    void Start()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agents = GameObject.FindGameObjectsWithTag("Agent");
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    // TODO: Add so that the destination is not updated every frame, unecessary computations
    void Update()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agents = GameObject.FindGameObjectsWithTag("Agent");

        GameObject[] allHostiles = towers.Concat(agents).ToArray();

        float[] distances = new float[allHostiles.Length];
        float[] towerDistances = new float[towers.Length];

        // Calculates the eucledian distance from the agent to all other hostiles
        for (int i = 0; i < allHostiles.Length; i++) 
        {
            if (transform.position != allHostiles[i].transform.position) // dont include agent itself
            {
                distances[i] = Vector3.Distance(transform.position, allHostiles[i].transform.position);
            }
            else
            {
                distances[i] = 2e21f; // ser till så att avståndet till sig själv inte ställer till problem
            }
        }
        // Calculates distance from agent to towers, might be able to optimize, currently duplicate calculations since they were calced in previous loop
        for (int i = 0; i < towers.Length; i++)
        {
            towerDistances[i] = Vector3.Distance(transform.position, towers[i].transform.position);
        }
        int minIndexHostiles = Array.IndexOf(distances, distances.Min());
        int minIndexTowers = Array.IndexOf(towerDistances, towerDistances.Min());

        // If enemy is within attack range
        if (distances[minIndexHostiles] <= attackRange)
        {
            enemy = allHostiles[minIndexHostiles];
            agent.isStopped = true; // stops agent from pathing
            rb.isKinematic = true; // adds physics to prevent agent from sliding while supposed to be still
            Debug.Log("Attacking agent");
        }

        // If no enemy is targeted but one is in range
        else if (!enemy && distances[minIndexHostiles] <= detectRange)
        {
            agent.destination = allHostiles[minIndexHostiles].transform.position;
        }

        // No enemy is targeted
        else if (!enemy)
        {
            // Agent sets destination to closest tower
            agent.destination = towers[minIndexTowers].transform.position;

            // allows the agent to walk again if it was in a fight
            agent.isStopped = false;
            rb.isKinematic = false;
        }

        Debug.Log(distances[minIndexHostiles]);
    }

    /* 

     private void OnCollisionEnter(Collision collision)
     {
         if (collision.gameObject.tag == "Agent")
         {            
            enemy = collision.gameObject;
             agent.isStopped = true; // stops agent from pathing
             rb.isKinematic = true; // adds physics to prevent agent from sliding while supposed to be still
             Debug.Log("Attacking agent");

         }
     }

     */
}
