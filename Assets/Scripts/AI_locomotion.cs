using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;

#if UNITY_EDITOR
using UnityEditor.UI;
#endif
using UnityEngine;
using UnityEngine.AI;

public class AIlocomotion : MonoBehaviour
{
    NavMeshAgent agent;
    [SerializeField] AI_combat combat;

    private GameObject[] towers;
    private GameObject[] agents;

    public float detectRange;

    // Start is called before the first frame update
    void Start()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agents = GameObject.FindGameObjectsWithTag("Agent");

        combat = GetComponent<AI_combat>();
        agent = GetComponent<NavMeshAgent>();
    }

    // If no tower is found, returns itself
    (GameObject, float) findClosestEnemy()
    {
        agents = GameObject.FindGameObjectsWithTag("Agent");

        (GameObject, float) closestAgent = (gameObject, float.MaxValue);
        
        for (int i = 0; i < agents.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, agents[i].transform.position);

            AI_combat ai_combat = agents[i].GetComponent<AI_combat>();
            AI_combat self = GetComponent<AI_combat>();

            if (ai_combat == null) // Kan ske om ett monster förstörs medan denna loop körs, ignorera alltså förstörda monster
            {
                continue;
            }

            if (dist < closestAgent.Item2 && ai_combat.team != self.team)
            {
                closestAgent = (agents[i], dist);
            }
        }

        return closestAgent;
    }

    // If no tower is found, returns itself
    (GameObject, float) findClosestTower()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");

        (GameObject, float) closestTower = (gameObject, float.MaxValue);

        for (int i = 0; i < towers.Length; i++)
        {
            float dist = Vector3.Distance(transform.position, towers[i].transform.position);

            AI_combat ai_combat = towers[i].GetComponent<AI_combat>();
            AI_combat self = GetComponent<AI_combat>();

            if (dist < closestTower.Item2 && ai_combat.team != self.team)
            {
                closestTower = (towers[i], dist);
            }
        }

        return closestTower;
    }

    // Update is called once per frame

    void Update()
    {
        if (!combat.inCombat)
        {
            agent.isStopped = false; // allows agent to path

            (GameObject, float) closestEnemy = findClosestEnemy();

            if (closestEnemy.Item2 <= detectRange) 
            {
                agent.destination = closestEnemy.Item1.transform.position;
            }
            else
            {
                (GameObject, float) closestTower = findClosestTower();
                agent.destination = closestTower.Item1.transform.position;
            }
        }
        else
        {
            agent.isStopped = true; // stops agent from pathing
            agent.velocity = Vector3.zero; // Stops agent immediately
        }

    }
}
