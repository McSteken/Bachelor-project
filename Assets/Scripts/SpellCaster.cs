using Palmmedia.ReportGenerator.Core.Reporting.Builders;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    public GameObject GrassSpellRight;
    public GameObject GrassSpellLeft;
    public GameObject LightningSpell;
    public GameObject WindSpell;
    public GameObject RightCursor;
    public GameObject LeftCursor;
    private int counterRight;
    private int counterLeft;
	private GameObject[] towers;
	private GameObject[] agents;
	// Start is called before the first frame update
	void Start()
    {
		GrassSpellRight.transform.position = Vector3.zero;
        counterRight = 0;
        counterLeft = 0;
		towers = GameObject.FindGameObjectsWithTag("Tower");
		agents = GameObject.FindGameObjectsWithTag("Agent");
	}

    public void NatureSpellLeft()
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
			if (transform.position != allHostiles[i].transform.position) // dont include agent itself
			{
				allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(GrassSpellLeft.transform.position, allHostiles[i].transform.position));
			}
			else
			{
				allHostilesDistances[i] = (allHostiles[i], 2e21f); // ser till så att avståndet till sig själv inte ställer till problem
			}
		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 5f && ai_combat.maxHealth > ai_combat.health && ai_combat.team == "Left")
            {
                ai_combat.health += 3;
            }
		}

		Debug.Log("Left");
    }
    public void NatureSpellRight()
    {
        counterRight++;
        if(counterRight > 5)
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
			if (transform.position != allHostiles[i].transform.position) // dont include agent itself
			{
				allHostilesDistances[i] = (allHostiles[i], Vector3.Distance(GrassSpellLeft.transform.position, allHostiles[i].transform.position));
			}
			else
			{
				allHostilesDistances[i] = (allHostiles[i], 2e21f); // ser till så att avståndet till sig själv inte ställer till problem
			}
		}
		for (int i = 0; i < allHostilesDistances.Length; i++)
		{
			AI_combat ai_combat = allHostilesDistances[i].Item1.GetComponent<AI_combat>();
			if (allHostilesDistances[i].Item2 < 5f && ai_combat.maxHealth > ai_combat.health && ai_combat.team == "Right")
			{
				ai_combat.health += 3;
			}
		}
		Debug.Log("Right");
    }
    public void GrassSpellActive(string Team)
    {
        Debug.Log("Hej");
        switch (Team)
        {
            case "Right":
                InvokeRepeating("NatureSpellRight",0,1f);
                break;
            case "Left":
				InvokeRepeating("NatureSpellLeft", 0, 1f);
				break;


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
    public void SpellPlacer(string Spell, Vector3 pos, string Side)
    {
        PositionAdjuster(ref pos, Side);
        GameObject clone;
        switch (Spell) {
            case "Nature Spell":
                if(Side == "Right")
                {
					GrassSpellRight.transform.position = pos;
					clone = Instantiate(GrassSpellRight);
					Destroy(clone, 5);
				}
				else if(Side == "Left")
                {
					GrassSpellLeft.transform.position = pos;
					clone = Instantiate(GrassSpellLeft);
					Destroy(clone, 5);
				}                
				GrassSpellActive(Side);               				
                
			    break;
            case "Electric Spell":
                LightningSpell.transform.position = pos;
                clone = Instantiate(LightningSpell);
                Destroy (clone, 3);
			    break;
            case "Wind Spell":
				WindSpell.transform.position = pos;
				clone = Instantiate(WindSpell);
				Destroy(clone, 6);
				break;
		}
            
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
