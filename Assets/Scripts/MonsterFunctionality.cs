using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using OpenCvSharp;
using OpenCvSharp.Demo;
using System;
using UnityEngine.UI;
using TMPro;

public class MonsterFunctionality : MonoBehaviour
{

	public GameObject monster;

	public GameObject prefabLocation;

	public reader cardFetcher;

	private CameraFeed cameraFeed;

	private string Team;
	SpawnRune SpawnRuneFunc;
	ManaSystem manaFunc;
	private Point2f[] relativePosition;
	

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
		/* Kallar p� spawnSpell. TODO: G�r att denna endast kallas d� det �r en spell 
		 * och inte ett monster samt best�m team och kalla p� r�tt spawn funktion (left/right).*/
			if (Team == "Right")
			{
				SpawnRuneFunc.SpawnSpellRight("Lightning", Team);
			}
			else if (Team == "Left")
			{
				SpawnRuneFunc.SpawnSpellLeft("Grass", Team);
			}

			// Generate random id for testing
			int id = (int)UnityEngine.Random.Range(0.0f, 2.0f);
		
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
			monsterAI.GetComponent<AI_combat>().elementType = cardFetcher.newCardList.Card[id].type;
			monsterAI.GetComponent<AI_combat>().health = cardFetcher.newCardList.Card[id].health;
			monsterAI.GetComponent<AI_combat>().baseDamage = cardFetcher.newCardList.Card[id].baseDamage;
			monsterAI.GetComponent<AIlocomotion>().attackRange = cardFetcher.newCardList.Card[id].attackRange;
			// [attackSpeed]
			monsterAI.GetComponent<AIlocomotion>().detectRange = cardFetcher.newCardList.Card[id].detectRange;
			// [personality]
			monsterAI.GetComponent<NavMeshAgent>().speed = cardFetcher.newCardList.Card[id].movementspeed;
		// declare team
			if (relativePosition[id].X > 0.5)
			{
				monsterAI.GetComponent<AI_combat>().team = "Right";
			}
			else
			{
				monsterAI.GetComponent<AI_combat>().team = "Left";
			}

			Debug.Log("Monster Spawned with id: " + id);
	}

    public int AssignRandomToDigitalCard(ref GameObject digitalCard)
    {
        int id = (int)UnityEngine.Random.Range(0.0f, 18.0f);

        TextMeshProUGUI nameText = digitalCard.transform.Find("NameText").gameObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI typeText = digitalCard.transform.Find("TypeText").gameObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI healthText = digitalCard.transform.Find("HealthText").gameObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI damageText = digitalCard.transform.Find("DamageText").gameObject.GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI manaText = digitalCard.transform.Find("ManaText").gameObject.GetComponent<TextMeshProUGUI>();

        nameText.text = cardFetcher.newCardList.Card[id].name;
        typeText.text = cardFetcher.newCardList.Card[id].type;
        healthText.text = "Health: " + cardFetcher.newCardList.Card[id].health.ToString();
        damageText.text = "Damage: " + cardFetcher.newCardList.Card[id].baseDamage.ToString();
        manaText.text = "Mana cost: " + cardFetcher.newCardList.Card[id].mana.ToString();

        return id;
    }

	// Start is called before the first frame update
	void Start()
	{	
		SpawnRuneFunc = GameObject.FindObjectOfType(typeof(SpawnRune)) as SpawnRune;
		manaFunc = GameObject.FindObjectOfType(typeof(ManaSystem)) as ManaSystem;
		Team = "";
		// Locate where in the hierarchy to spawn the monster
		prefabLocation = GameObject.Find("Funktionalitet - spelplan");

		//cardFetcher och cameraFeed blir tillg�ngliga
		cardFetcher = FindObjectOfType<reader>();
		Debug.Log(cardFetcher.newCardList.Card[0].name);
		cameraFeed = FindObjectOfType<CameraFeed>();
		

	}

	// Update is called once per frame
	void Update()
	{
		int[] ids = cameraFeed.getIds();		
		Point2f[] relativePosition = cameraFeed.getRelativePosition();
	}

	// Kan ta bort denna, räknas ut i ArUcoreder
	
}
