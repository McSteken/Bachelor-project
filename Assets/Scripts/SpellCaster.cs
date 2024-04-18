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
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void SpellPlacer(string Spell, Vector3 posLeft, Vector3 posRight)
    {
        GameObject clone;
        switch (Spell) {
            case "Grass":
                Debug.Log(posRight);
                GrassSpell.transform.position = posLeft;
                clone = Instantiate(GrassSpell);
                Destroy(clone, 5);
			break;
            case "Fire":

			break;
		}
            
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
