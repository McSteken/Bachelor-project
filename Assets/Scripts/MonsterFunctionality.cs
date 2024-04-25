using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using OpenCvSharp;
using OpenCvSharp.Demo;
using System;
using UnityEngine.UI;

public class MonsterFunctionality : MonoBehaviour
{

	public GameObject monster;

	public GameObject prefabLocation;

	public reader cardFetcher;

	private CameraFeed cameraFeed;

	private string Team;
	SpawnRune temp;
	

	public GameObject[] monsterList;
	public void setTeamRight()
	{
		Team = "Right";
	}
	public void setTeamLeft()
	{
		Team = "Left";
	}

	public void spawnMonster()
	{

        // Generate random id for testing
        int id = (int)UnityEngine.Random.Range(0.0f, 2.0f);

		// Check if the played card is a spell or a monster
		if(cardFetcher.newCardList.Card[id].spell == true ) // Spell
		{

            /* Kallar på spawnSpell. TODO: Gör att denna endast kallas då det är en spell 
	 	 * och inte ett monster samt bestäm team och kalla på rätt spawn funktion (left/right).*/
            if (Team == "Right")
            {
                Debug.Log("Right");
                temp.SpawnSpellRight("Lightning", Team);
            }
            else if (Team == "Left")
            {
                Debug.Log("Left");
                temp.SpawnSpellLeft("Grass", Team);
            }

        }
		else // Monster
		{

            // Temp vector for spawnlocation. Will be replaced by position from Aruco.
            Vector3 spawnPosition = new Vector3(0, 40, 0);

            // Temp quaternion for spawnrotation. Will be replaced so that the monster faces towards the enemy depending on which team the monster is spawned in.
            Quaternion spawnRotation = new Quaternion(0, 0, 0, 0);

            // Spawns defined monster at "spawnLocation" with rotation set to "spawnRotation". 
            GameObject monsterAI = Instantiate(monsterList[id], spawnPosition, spawnRotation);

            // Makes the monster a child of "Funktionalitet - spelplan"
            monsterAI.transform.parent = prefabLocation.transform;

            // Resets scale to 1, since it for some reason was around 0.1 by default
            //monsterAI.transform.localScale = Vector3.one;



            // Set attributes for monster from id
            // [mana]
            monsterAI.name = cardFetcher.newCardList.Card[id].name;
            monsterAI.GetComponent<AI_combat>().team = Team;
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

	}

	// Start is called before the first frame update
	void Start()
	{	
		temp = GameObject.FindObjectOfType(typeof(SpawnRune)) as SpawnRune;
		
		Team = "";
		// Locate where in the hierarchy to spawn the monster
		prefabLocation = GameObject.Find("Funktionalitet - spelplan");

		//cardFetcher och cameraFeed blir tillgängliga
		cardFetcher = FindObjectOfType<reader>();
		Debug.Log(cardFetcher.newCardList.Card[0].name);
		cameraFeed = FindObjectOfType<CameraFeed>();

	}

	// Update is called once per frame
	void Update()
	{
		int[] ids = cameraFeed.getIds();
		Point2f[][] corners = cameraFeed.getCorners();
		var position = calculatePosition(corners, ids);
	}

	Point2f calculatePosition(Point2f[][] corners, int[] ids)
	{
		Point2f position = new Point2f();

		// Calculate the position of the blue marker as the average of the corner coordinates
		for (int i = 0; i < ids.Length; i++)
		{
			position = new Point2f(
				(corners[i][0].X + corners[i][1].X + corners[i][2].X + corners[i][3].X) / 4,
				(corners[i][0].Y + corners[i][1].Y + corners[i][2].Y + corners[i][3].Y) / 4
			);
		}

		return position;
	}
}
