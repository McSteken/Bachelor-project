using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;

public class SpawnRune : MonoBehaviour
{
    private bool Team;
    private string Type;
	private Vector3 minimapPosRight;
	private Vector3 minimapPosLeft;


	public TMP_Dropdown DropdownOption;

    public void DropdownSample(int index)
    {
        
        switch (DropdownOption.captionText.text)
        {
            case "Rock":
				Debug.Log(DropdownOption.captionText.text);
				Type = "Rock";
                break;
            case "Fire":
				Debug.Log(DropdownOption.captionText.text);
				Type = "Fire";
				break;
            case "Grass":
				Debug.Log(DropdownOption.captionText.text);
				Type = "Grass";
				break;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        Type = "Rock";
		Team = false;
		minimapPosRight = Vector3.zero;
		minimapPosLeft = Vector3.zero;
	}
    public void setPositionLeft(Vector3 pos)
    {       
         minimapPosLeft = pos;         
    }
	public void setPositionRight(Vector3 pos)
	{
		minimapPosRight = pos;
	}



	public void TeamToggle()
    {
        Team = !Team;
    }

    public void SpawnSpellRight()
    {
		SpellCaster temp = GameObject.FindObjectOfType(typeof(SpellCaster)) as SpellCaster;
        temp.SpellPlacer("Wind",minimapPosRight, "Right");
	}
	public void SpawnSpellLeft()
	{
		SpellCaster temp = GameObject.FindObjectOfType(typeof(SpellCaster)) as SpellCaster;
		temp.SpellPlacer("Lightning", minimapPosLeft, "Left");
	}
	public void Click()
    {
		RuneMaker temp = GameObject.FindObjectOfType(typeof(RuneMaker)) as RuneMaker;
		temp.RuneCreation(Team,Type);
	}
}
