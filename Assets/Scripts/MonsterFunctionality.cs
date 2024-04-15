using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class MonsterFunctionality : MonoBehaviour
{

    public GameObject monster;

    public GameObject prefabLocation;

    public reader cardFetcher;

    public void spawnMonster()
    {

        // Temp vector for spawnlocation. Will be replaced by position from Aruco.
        Vector3 spawnPosition = new Vector3(0, 40, 0);

        // Temp quaternion for spawnrotation. Will be replaced so that the monster faces towards the enemy depending on which team the monster is spawned in.
        Quaternion spawnRotation = new Quaternion(0, 0, 0, 0);

        // Spawns defined monster at "spawnLocation" with rotation set to "spawnRotation". 
        GameObject monsterAI = Instantiate(monster, spawnPosition, spawnRotation) as GameObject;

        // Makes the monster a child of "Funktionalitet - spelplan"
        monsterAI.transform.parent = prefabLocation.transform;
       
        // Resets scale to 1, since it for some reason was around 0.1 by default
        monsterAI.transform.localScale = Vector3.one;




        // Generate random id for testing
        int id = (int)Random.Range(0.0f, 59.0f);



        // Set attributes for monster from id
        // [mana]
        monsterAI.name = cardFetcher.newCardList.Card[id].name;
        //monsterAI.GetComponent<AI_combat>().team = cardFetcher.newCardList.Card[id].team;
        monsterAI.GetComponent<AI_combat>().elementType = cardFetcher.newCardList.Card[id].type;
        monsterAI.GetComponent<AI_combat>().health = cardFetcher.newCardList.Card[id].health;
        monsterAI.GetComponent<AI_combat>().baseDamage = cardFetcher.newCardList.Card[id].baseDamage;
        monsterAI.GetComponent<AIlocomotion>().attackRange = cardFetcher.newCardList.Card[id].attackRange;
        // [attackSpeed]
        monsterAI.GetComponent<AIlocomotion>().detectRange = cardFetcher.newCardList.Card[id].detectRange;
        // [personality]
        monsterAI.GetComponent<NavMeshAgent>().speed = cardFetcher.newCardList.Card[id].movementspeed;

        Debug.Log("Monster Spawned with id: " + id);

    }
    
    // Start is called before the first frame update
    void Start()
    {

        // Locate where in the hierarchy to spawn the monster
        prefabLocation = GameObject.Find("Funktionalitet - spelplan");

       
        cardFetcher = FindObjectOfType<reader>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
