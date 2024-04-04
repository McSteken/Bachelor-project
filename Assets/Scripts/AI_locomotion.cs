using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

public class AIlocomotion : MonoBehaviour
{
    NavMeshAgent agent;

    private GameObject[] towers;
    private GameObject[] agents;

    public GameObject enemy = null;

    public float detectRange;
    public float attackRange;

    // Start is called before the first frame update
    void Start()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agents = GameObject.FindGameObjectsWithTag("Agent");
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    // TODO: Add so that the destination is not updated every frame, unecessary computations
    void Update()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agents = GameObject.FindGameObjectsWithTag("Agent");

        GameObject[] allHostiles = towers.Concat(agents).ToArray();

        (GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

        // Calculates the eucledian distance from the agent to all other hostiles
        for (int i = 0; i < allHostiles.Length; i++)
        {
            if (transform.position != allHostiles[i].transform.position) // dont include agent itself
            {
                allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(transform.position, allHostiles[i].transform.position));
            }
            else
            {
                allHostilesDistances[i] = (allHostiles[i], 2e21f); // ser till så att avståndet till sig själv inte ställer till problem
            }
        }

        // Sorts the hostiles in increasing order of distance
        Array.Sort(allHostilesDistances, (x, y) => x.Item2.CompareTo(y.Item2));

        int minIndexHostiles = 0;
        int minIndexTowers = 0;

        for (int i = 0; i < allHostilesDistances.Length; i++)
        {
            AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
            AI_combat self = GetComponent<AI_combat>();

            // Finds closest hostile
            if (ai_combat.team != self.team)
            {
                minIndexHostiles = i;
                break;
            }
        }
        
        for (int i = 0; i < allHostilesDistances.Length; i++)
        {
            AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
            AI_combat self = GetComponent<AI_combat>();

            // Finds closest tower
            if (ai_combat.team != self.team && allHostilesDistances[i].Item1.tag == "Tower")
            {
                minIndexTowers = i;
                break;
            }
        }

        
        /*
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
        */




        // If enemy is within attack range
        if (allHostilesDistances[minIndexHostiles].Item2 <= attackRange)
        {
            enemy = allHostilesDistances[minIndexHostiles].Item1;
            agent.isStopped = true; // stops agent from pathing
            agent.velocity = Vector3.zero; // Stops agent immediately
            Debug.Log("Attacking agent");
        }

        // If no enemy is targeted but one is in range
        else if (!enemy && allHostilesDistances[minIndexHostiles].Item2 <= detectRange)
        {
            agent.destination = allHostilesDistances[minIndexHostiles].Item1.transform.position;
        }

        // No enemy is targeted
        else if (!enemy)
        {
            // Agent sets destination to closest tower
            agent.destination = allHostilesDistances[minIndexTowers].Item1.transform.position;

            // allows the agent to walk again if it was in a fight
            agent.isStopped = false;
            // rb.isKinematic = false;
        } 
    }
}
