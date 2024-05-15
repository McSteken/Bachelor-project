using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;
#if UNITY_EDITOR
using UnityEditor.Experimental.GraphView;
#endif

public class SpawnRune : MonoBehaviour
{
    private bool Team;
    private string Type;
	private Vector3 minimapPosRight;
	private Vector3 minimapPosLeft;
	private string TeamSide;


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
		string spell = "Nature Spell";
		string Team = "Right";
		SpellCaster temp = GameObject.FindObjectOfType(typeof(SpellCaster)) as SpellCaster;
		temp.SpellPlacer(spell, minimapPosRight, Team);
	}
}
