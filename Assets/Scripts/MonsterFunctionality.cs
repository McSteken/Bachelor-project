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
using System.Drawing;
using UnityEngine.UIElements;
using static reader;

public class MonsterFunctionality : MonoBehaviour
{
    public GameObject noManaTextLeft;
	public GameObject noManaTextRight;
    public GameObject canvasLocation;
	
    [SerializeField] private AudioClip spawnSound;
    [SerializeField] private AudioClip noManaSound;

    private AudioSource audioSource;

	private Camera cam;

	public GameObject prefabLocation;

	public reader cardFetcher;

	private CameraFeed cameraFeed;

    public ManaSystem manaSystem;

	SpawnRune temp;

	public GameObject[] monsterList;

    public GameObject spawnEffectObject;

    public GameObject TeamIdentifier;

    public int LastPlayedLeft;
    public int LastPlayedRight;
	
    // Returns 0 if monster was not able to spawn, otherwise 1
	public int spawnMonster(Vector3 position, int id, string Team)
	{

        // Generate random id for testing
        //int id = (int)UnityEngine.Random.Range(0.0f, 2.0f);
        Debug.Log(cardFetcher.newCardList.Card.Length);
		// Check if the played card is a spell or a monster
		if(cardFetcher.newCardList.Card[id].spell == true ) // Spell
		{

            /* Kallar p� spawnSpell. TODO: G�r att denna endast kallas d� det �r en spell 
	 	 * och inte ett monster samt best�m team och kalla p� r�tt spawn funktion (left/right).*/

            if (Team == "Right")
            {
                Debug.Log("Right");
                temp.SpawnSpellRight(cardFetcher.newCardList.Card[id].name, Team);
            }
            else if (Team == "Left")
            {
                Debug.Log("Left");
                temp.SpawnSpellLeft(cardFetcher.newCardList.Card[id].name, Team);
            }

        }
		else // Monster
		{

            // Temp vector for spawnlocation. Will be replaced by position from Aruco.


            Vector3 spawnPosition = position;


            // Temp quaternion for spawnrotation. Will be replaced so that the monster faces towards the enemy depending on which team the monster is spawned in.
            Quaternion spawnRotation = new Quaternion(0, 90, 0, 0);

            if (Team == "Left")
            {
                spawnRotation.y = 90;
            }
            else
            {
                spawnRotation.y = 0;
            }


            

            // Spawns defined monster at "spawnLocation" with rotation set to "spawnRotation". 
            GameObject monsterAI = Instantiate(monsterList[id], spawnPosition, spawnRotation);
			//GameObject clone = Instantiate(TeamIdentifier, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 0)) as GameObject;
			// clone.transform.SetParent(monsterAI.transform);
			//clone.transform.localPosition = new Vector3(0,5,0);'
            if(Team == "Left")
            {
				monsterAI.transform.GetComponentInChildren<Graphic>().color = new UnityEngine.Color(253f / 255f, 34f / 255f, 72f / 255f);
			}
			
			else if(Team == "Right")
            {
				monsterAI.transform.GetComponentInChildren<Graphic>().color = new UnityEngine.Color(47f/255f, 214f / 255f, 62f / 255f);
			}
			monsterAI.GetComponent<AI_combat>().manaCost = cardFetcher.newCardList.Card[id].mana;

            if(manaSystem.cardAffordable(monsterAI.GetComponent<AI_combat>().manaCost, manaSystem.currentManaLeft) && Team != "Left")
            {
                manaSystem.UseCard(monsterAI.GetComponent<AI_combat>().manaCost,ref manaSystem.currentManaLeft);

                // Plays sound when card is placed
                audioSource.PlayOneShot(spawnSound);

                // Particle effect that plays when card is placed
				GameObject spawnEffect = Instantiate(spawnEffectObject, spawnPosition, spawnRotation);
				Destroy(spawnEffect, 3);
			}
            else if (manaSystem.cardAffordable(monsterAI.GetComponent<AI_combat>().manaCost, manaSystem.currentManaRight) && Team != "Right")
            {
                manaSystem.UseCard(monsterAI.GetComponent<AI_combat>().manaCost,ref manaSystem.currentManaRight);

                // Plays sound when card is placed
                audioSource.PlayOneShot(spawnSound);

                // Particle effect that plays when card is placed
                GameObject spawnEffect = Instantiate(spawnEffectObject, spawnPosition, spawnRotation);
				Destroy(spawnEffect, 3);
			}
            else
            {
                if(Team == "Right")
                {
                    LastPlayedRight = 900;
					//GameObject noMana = Instantiate(noManaTextRight);
					//noMana.transform.parent = canvasLocation.transform;
					//noMana.gameObject.transform.localPosition *= -1;

				}
                else if(Team == "Left")
                {
                    LastPlayedLeft = 900;
					//GameObject noMana = Instantiate(noManaTextLeft);
					//noMana.transform.parent = canvasLocation.transform;
				}
                Debug.Log("Not enough mana");
                Destroy(monsterAI);
                audioSource.PlayOneShot(noManaSound);
                return 0;
            }

            // Makes the monster a child of "Funktionalitet - spelplan"
            //monsterAI.transform.parent = prefabLocation.transform;

            // Resets scale to 1, since it for some reason was around 0.1 by default
            //monsterAI.transform.localScale = Vector3.one;



            // Set attributes for monster from id
            // [mana]
            monsterAI.name = cardFetcher.newCardList.Card[id].name;
            monsterAI.GetComponent<AI_combat>().team = Team;
            monsterAI.GetComponent<AI_combat>().elementType = cardFetcher.newCardList.Card[id].type;
            monsterAI.GetComponent<AI_combat>().health = cardFetcher.newCardList.Card[id].health;
            monsterAI.GetComponent<AI_combat>().baseDamage = cardFetcher.newCardList.Card[id].baseDamage;
            monsterAI.GetComponent<AI_combat>().attackCooldown = (1 / (float)cardFetcher.newCardList.Card[id].attackSpeed) * UnityEngine.Random.Range(0.95f, 1.0f);
            

            // Sätter base attackrange till 30, om dem har en högre i databasen får dem den. Detta är för att monster intersectar varandra och torn med attack range < 30
            monsterAI.GetComponent<AI_combat>().attackRange = 50;
            if (cardFetcher.newCardList.Card[id].attackRange > 50)
            {
                monsterAI.GetComponent<AI_combat>().attackRange = cardFetcher.newCardList.Card[id].attackRange;
            }
            
            // [attackSpeed]
            monsterAI.GetComponent<AIlocomotion>().detectRange = cardFetcher.newCardList.Card[id].detectRange;
            // [personality]
            monsterAI.GetComponent<NavMeshAgent>().speed = cardFetcher.newCardList.Card[id].movementspeed;

            Debug.Log("Monster Spawned with id: " + id);

            
        }
        return 1;
	}

    public int AssignRandomToDigitalCard(ref GameObject digitalCard)
    {
        int id = (int)UnityEngine.Random.Range(0.0f, 29); // cardFetcher.newCardList.Card.Length-1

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
		temp = GameObject.FindObjectOfType(typeof(SpawnRune)) as SpawnRune;
		manaSystem = GameObject.FindObjectOfType(typeof(ManaSystem)) as ManaSystem;
		// Locate where in the hierarchy to spawn the monster
		prefabLocation = GameObject.Find("Funktionalitet - spelplan");

		//cameraFeed blir tillg�ngliga
		cameraFeed = FindObjectOfType<CameraFeed>();

        cam = Camera.main;
        LastPlayedLeft = 900;
        LastPlayedRight = 900;

        audioSource = GetComponent<AudioSource>();
	}

	// CardFetcher has to be assigned asap so that other scripts can call the spawner
    private void Awake()
    {
        cardFetcher = FindObjectOfType<reader>();
    }

    public void SpawnButton(string Team)
    {
        

        List<(Point2f, int)> arucoMarkers = cameraFeed.getArucoMarkers();

        Vector3 worldPostion = new Vector3();

        for (int i = 0; i < arucoMarkers.Count; i++)
        {
            // Calculates the worldposition from the screenspace
            worldPostion = cam.ScreenToWorldPoint(new Vector3(Screen.width * arucoMarkers[i].Item1.X, Screen.height * arucoMarkers[i].Item1.Y, 814.0065f));
            worldPostion.y = 40;
            worldPostion.x *= -1;

            if (arucoMarkers[i].Item1.X < 0.5 && Team == "Left" && LastPlayedLeft != arucoMarkers[i].Item2)
            {
                
				int t = spawnMonster(worldPostion, arucoMarkers[i].Item2, Team);
                if(t == 1)
                {
					LastPlayedLeft = arucoMarkers[i].Item2;

				}
			}
            else if(arucoMarkers[i].Item1.X > 0.5 && Team == "Right" && LastPlayedRight != arucoMarkers[i].Item2)
            {
               
				int t = spawnMonster(worldPostion, arucoMarkers[i].Item2, Team);
                if(t == 1)
                {
					LastPlayedRight = arucoMarkers[i].Item2;
				}
			}
			
        }
    }

    // Update is called once per frame
    void Update()
	{
        
	}
}
