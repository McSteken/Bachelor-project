using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpellCaster : MonoBehaviour
{
    public GameObject GrassSpell;
    public GameObject LightningSpell;
    public GameObject WindSpell;
    public GameObject RightCursor;
    public GameObject LeftCursor;
    private int counterRight;
    private int counterLeft;
    // Start is called before the first frame update
    void Start()
    {
        counterRight = 0;
        counterLeft = 0;    
    }
    public void GrassSpellActive()
    {
        for(int i = 0; i < 5; i++)
        {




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
                GrassSpell.transform.position = pos;
				//StartCoroutine(GrassSpellActive());
                
				clone = Instantiate(GrassSpell);
                Destroy(clone, 5);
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
