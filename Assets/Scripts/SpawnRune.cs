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
    private string temp;
    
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
		// Update is called once per frame


	}

   

    public void TeamToggle()
    {
        Team = !Team;
    }

    
    public void Click()
    {
		RuneMaker temp = GameObject.FindObjectOfType(typeof(RuneMaker)) as RuneMaker;
		temp.RuneCreation(Team,Type);
	}
}
