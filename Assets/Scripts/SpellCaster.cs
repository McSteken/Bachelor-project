#if UNITY_EDITOR
using Palmmedia.ReportGenerator.Core.Reporting.Builders;
#endif
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    public GameObject NatureSpellRight;
    public GameObject NatureSpellLeft;
    public GameObject LightningSpellRight;
	public GameObject LightningSpellLeft;
	public GameObject WindSpellRight;
	public GameObject WindSpellLeft;
	public GameObject WaterSpellRight;
	public GameObject WaterSpellLeft;
	public GameObject FireSpellRight;
	public GameObject FireSpellLeft;
	public GameObject RockSpellRight;
	public GameObject RockSpellLeft;
	public GameObject RightCursor;
    public GameObject LeftCursor;
    private int counterRight;
    private int counterLeft;
	private GameObject[] towers;
	private GameObject[] agents;
	// Start is called before the first frame update
	void Start()
    {
		
        counterRight = 0;
        counterLeft = 0;
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");
	}

    public void NatureSpellLeftActive()
    {
        
        counterLeft++;
        if(counterLeft > 5)
        {
            CancelInvoke("NatureSpellLeft");
        }
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{			
				allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(NatureSpellLeft.transform.position, allHostiles[i].transform.position));			
		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.maxHealth > ai_combat.health && ai_combat.team == "Left")
            {
                ai_combat.health += 15f;
            }
		}

		Debug.Log("Left");
    }
    public void NatureSpellRightActive()
    {
        counterRight++;
        if(counterRight > 4)
        {
            CancelInvoke("NatureSpellRight");
        }
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
				allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(NatureSpellRight.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.maxHealth > ai_combat.health && ai_combat.team == "Right")
			{
				ai_combat.health += 15f;
			}
		}
		Debug.Log("Right");
    }
	public void LightningSpellRightActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellRight.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Right")
			{
				ai_combat.health -= 175f;
			}
		}
	}
	public void LightningSpellLeftActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Left")
			{
				ai_combat.health -= 175f;
			}
		}
	}
	public void WindSpellRightActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team == "Right")
			{
				ai_combat.baseDamage += 30f;
			}
		}
	}
	public void WindSpellLeftActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team == "Left")
			{
				ai_combat.baseDamage += 30f;
			}
		}
	}
	public void WaterSpellRightActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team == "Right")
			{
				ai_combat.health += 150f;
			}
		}
	}
	public void WaterSpellLeftActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team == "Left")
			{
				ai_combat.health += 150f;
			}
		}
	}
	public void FireSpellRightActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Right")
			{
				ai_combat.health -= 18f;
			}
		}
	}
	public void FireSpellLeftActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Left")
			{
				ai_combat.health -= 18f;
			}
		}
	}
	public void RockSpellRightActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Right")
			{
				ai_combat.baseDamage -= 25f;
			}
		}
	}
	public void RockSpellLeftActive()
	{
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");

		GameObject[] allHostiles = towers.Concat(agents).ToArray();

		(GameObject, float)[] allHostilesDistances = new (GameObject, float)[allHostiles.Length]; // A tuple

		// Calculates the eucledian distance from the agent to all other hostiles
		for (int i = 0; i < allHostiles.Length; i++)
		{
			allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(LightningSpellLeft.transform.position, allHostiles[i].transform.position));

		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 25f && ai_combat.team != "Right")
			{
				ai_combat.baseDamage -= 25f;
			}
		}
	}

	public void PositionAdjuster(ref Vector3 pos, string Side)
    {
		if (Side == "Left")
        {
			Debug.Log(pos.z);
			float xLeftMin = -28.2311f;
			int yLeftMin = -12;
			pos.x = -180 + 15f * (pos.x - yLeftMin);
			pos.z = 275 + 15f * (pos.z - xLeftMin);
			
		}
        else if (Side == "Right")
        {
			float xRightMin = -29.3f;
			int yRightMin = -12;
			pos.x = -180 + 15f * (pos.x - yRightMin);
			pos.z = 265 + 15f * (pos.z - xRightMin);

		}
        else
        {
            Debug.Log("Ett lag stämmer inte i PositionAdjuster!");
        }

        
		pos.y = 34;
        //PositionRight.y = 34;
		//Debug.Log(positionLeft.z - xLeftMin);

         
    }
    public void SpellPlacer(string Spell, Vector3 pos, string Team)
    {
        PositionAdjuster(ref pos, Team);
        GameObject clone;
		if(Team == "Right")
		{
			switch (Spell)
			{
				case "Nature Spell": //Healar teamet over time
					
					NatureSpellRight.transform.position = pos;
					clone = Instantiate(NatureSpellRight);
					Destroy(clone, 5);
					InvokeRepeating("NatureSpellRightActive", 1, 0.33f);

					break;
				case "Electric Spell":  //Instant damage
					LightningSpellRight.transform.position = pos;
					clone = Instantiate(LightningSpellRight);
					Destroy(clone, 3);
					LightningSpellRightActive();
					break;
				case "Wind Spell":  //
					WindSpellRight.transform.position = pos;
					clone = Instantiate(WindSpellRight);
					Destroy(clone, 6);
					WindSpellRightActive();
					break;
				case "Water Spell":  //
					WaterSpellRight.transform.position = pos;
					clone = Instantiate(WaterSpellRight);
					Destroy(clone, 6);
					WaterSpellRightActive();
					break;
				case "Fire Spell":  //
					FireSpellRight.transform.position = pos;
					clone = Instantiate(FireSpellRight);
					Destroy(clone, 6);
					InvokeRepeating("FireSpellRightActive", 1, 0.33f);
					break;
				case "Rock Spell":  //
					RockSpellRight.transform.position = pos;
					clone = Instantiate(RockSpellRight);
					Destroy(clone, 6);
					RockSpellRightActive();
					break;
			}
		}
		else if(Team == "Left")
		{
			switch (Spell)
			{
				case "Nature Spell": //Healar teamet over time
					
					NatureSpellLeft.transform.position = pos;
					clone = Instantiate(NatureSpellLeft);
					Destroy(clone, 5);
					InvokeRepeating("NatureSpellLeftActive", 1f, 0.33f);

					break;
				case "Electric Spell":  //Instant damage
					LightningSpellRight.transform.position = pos;
					clone = Instantiate(LightningSpellRight);
					Destroy(clone, 3);
					LightningSpellLeftActive();
					break;
				case "Wind Spell":  //
					WindSpellRight.transform.position = pos;
					clone = Instantiate(WindSpellRight);
					Destroy(clone, 6);
					WindSpellLeftActive();
					break;
				case "Water Spell":  //
					WaterSpellRight.transform.position = pos;
					clone = Instantiate(WaterSpellRight);
					Destroy(clone, 6);
					WaterSpellLeftActive();
					break;
				case "Fire Spell":  //
					FireSpellRight.transform.position = pos;
					clone = Instantiate(FireSpellRight);
					Destroy(clone, 6);
					InvokeRepeating("FireSpellLeftActive", 1, 0.33f);
					break;
				case "Rock Spell":  //
					RockSpellRight.transform.position = pos;
					clone = Instantiate(RockSpellRight);
					Destroy(clone, 6);
					RockSpellLeftActive();
					break;
			}
		}
        
            
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
