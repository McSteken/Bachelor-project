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
	private string TeamSide;


	public TMP_Dropdown DropdownOption;

	//Functionen är onödig och används endast i debug behov.
    public void DropdownSample(int index)
    {
        
        switch (DropdownOption.captionText.text)
        {
            case "Rock":				
				Type = "Rock";
                break;
            case "Fire":				
				Type = "Fire";
				break;
            case "Grass":				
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
	public void setTeamRight()
	{
		TeamSide = "Right";
	}
	public void setTeamLeft()
	{
		TeamSide = "Left";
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

    public void SpawnSpellRight(string spell, string Team)
    {
		SpellCaster temp = GameObject.FindObjectOfType(typeof(SpellCaster)) as SpellCaster;
        temp.SpellPlacer(spell,minimapPosRight, Team);
	}
	public void SpawnSpellLeft(string spell, string Team)
	{
		SpellCaster temp = GameObject.FindObjectOfType(typeof(SpellCaster)) as SpellCaster;
		temp.SpellPlacer(spell, minimapPosLeft, Team);
	}
	public void Click()
    {
		RuneMaker temp = GameObject.FindObjectOfType(typeof(RuneMaker)) as RuneMaker;
		temp.RuneCreation(Team,Type);
	}
}
