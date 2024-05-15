using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
#if UNITY_EDITOR
using UnityEditor.UI;
#endif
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

        if (this.gameObject.tag != "Tower")
        {
            agent = GetComponent<NavMeshAgent>();
        }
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

        // If enemy is within attack range
        if (allHostilesDistances[minIndexHostiles].Item2 <= attackRange)
        {
            enemy = allHostilesDistances[minIndexHostiles].Item1;
            if (this.gameObject.tag != "Tower")
            {
                agent.isStopped = true; // stops agent from pathing
                agent.velocity = Vector3.zero; // Stops agent immediately
            }
        }

        // If no enemy is targeted but one is in range
        else if (!enemy && allHostilesDistances[minIndexHostiles].Item2 <= detectRange)
        {
            if (this.gameObject.tag != "Tower")
            {
                agent.destination = allHostilesDistances[minIndexHostiles].Item1.transform.position;
            }
        }

        // No enemy is targeted
        else if (!enemy)
        {
            if (this.gameObject.tag != "Tower")
            {
                // Agent sets destination to closest tower
                agent.destination = allHostilesDistances[minIndexTowers].Item1.transform.position;

                // allows the agent to walk again if it was in a fight
                agent.isStopped = false;
            }
        } 
    }
}
