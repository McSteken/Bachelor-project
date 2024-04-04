using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal.Internal;
using UnityEngine.UIElements;

public class RuneMaker : MonoBehaviour
{
	public GameObject Effekt;
    public GameObject Rune;	
	private List<GameObject> FullRune;
    private List<bool> RuneState;
    private GameObject clone;

	public float DistanceCalc(Vector3 x, Vector3 y)
	{

        return Vector3.Distance(x, y);
	}
	// Start is called before the first frame update
	void Start()
    {
		clone = Instantiate(Effekt);
		
		FullRune = new List<GameObject>();
		RuneState = new List<bool>();
		
		/*
		
		for (int i = 0; i < 20; i++) {
			

			FullRune.Add(Instantiate(Runetemp));
			
			RuneState.Add(false);
            
        }
		
		
		int q = 0;
		foreach (GameObject go in FullRune)
		{
			
			go.transform.position = new Vector3(8*Mathf.Cos(q), 763, 8*Mathf.Sin(q)-50);
			
			q++;
			
		}*/

	}

	// Update is called once per frame
	void Update()
    {   
          
		clone.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
        //Debug.Log(clone.transform.position);
		if(RuneState.Count > 0 ) {
			for (int i = 0; i < FullRune.Count; i++)
			{
				if (Vector3.Distance(clone.transform.position, FullRune[i].transform.position) < 1)
				{

					Debug.Log(RuneState[i]);
					RuneState[i] = true;
				}
			}
		}
	}

	public void RuneCreation(bool Team, string Type)
	{
		Debug.Log(Type);
		for (int t = 0; t < FullRune.Count;t++)
		{
			Destroy(FullRune[t]);
			
		}
		while(RuneState.Count > 0 ) 
		{
			FullRune.Clear();
			RuneState.Clear();
		}
			
		GameObject Runetemp;
		Runetemp = Rune;
		for (int i = 0; i < 20; i++)
		{


			FullRune.Add(Instantiate(Runetemp));

			RuneState.Add(false);

		}

		int q = 0;
		foreach (GameObject go in FullRune)
		{
			switch (Team)
			{
				case false:
					go.transform.position = new Vector3(4 * Mathf.Cos(q), 763, 4 * Mathf.Sin(q) - 50-10);
					//go.SetActive(false); //Kan vara bra om man inte vill se objekten, men bra med att se objekten under skapelsen av runorna.
					q++;
					break;
				
				case true:
					go.transform.position = new Vector3(4 * Mathf.Cos(q), 763, 4 * Mathf.Sin(q) - 50+10);
					q++;
					break;
			}
		}
	}
}
