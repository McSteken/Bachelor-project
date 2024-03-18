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
    
    float[] distances;

    public GameObject[] towers;

    public GameObject enemy = null;

    // Start is called before the first frame update
    void Start()
    {
        towers = GameObject.FindGameObjectsWithTag("Tower");
        agent = GetComponent<NavMeshAgent>();
        rb = GetComponent<Rigidbody>();
        distances = new float[towers.Length];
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

        if (!enemy)
        {
            // Agent sets destination to closest tower
            agent.destination = towers[minIndex].transform.position;

            // allows the agent to walk again
            agent.isStopped = false;
            rb.isKinematic = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Agent")
        {
            enemy = collision.gameObject;
            agent.isStopped = true; // stops agent from pathing
            rb.isKinematic = true; // adds physics to prevent agent from sliding while supposed to be still
            Debug.Log("Collision with agent");
        }
    }
}
