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
	public GameObject SpellPlacerLeft;
	public GameObject SpellPlacerRight;
	//private List<List<GameObject>> FullRune;
	private List<GameObject> FullRuneRight;
	private List<GameObject> FullRuneLeft;
	private List<bool> RuneStateRight;
	private List<bool> RuneStateLeft;
    private GameObject clone;
	private GameObject cloneLeft;
	private GameObject cloneRight;
	private int numberOfTruePointsRight;
	private int numberOfTruePointsLeft;
	private bool LeftTeamRuneActive;
	private bool RightTeamRuneActive;



	

	// Start is called before the first frame update
	void Start()
    {
		SpellPlacerLeft.SetActive(true);
		SpellPlacerRight.SetActive(true);
		clone = Instantiate(Effekt);
		numberOfTruePointsRight = 0;
		numberOfTruePointsLeft = 0;
		FullRuneLeft = new List<GameObject>();
		FullRuneRight = new List<GameObject>();
		RuneStateLeft = new List<bool>();
		RuneStateRight = new List<bool>();
	}


	// Update is called once per frame
	void Update()
    {           
		//Hämtar Kamerans position.
		clone.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
		UpdateRune(ref FullRuneLeft,ref  RuneStateLeft,ref numberOfTruePointsLeft,ref LeftTeamRuneActive, clone.transform.position);
		UpdateRune(ref FullRuneRight,ref  RuneStateRight,ref numberOfTruePointsRight,ref RightTeamRuneActive,clone.transform.position);
		miniMapFunc(clone.transform.position);
	}

	//Skapar Runorna och sätter vissa globala variabler. Inargumenten är Vänster- eller Höger-RunListan, Vänster- eller Höger-RunStateListan
	//, Laget samt typen av monster (Sten, Eld, Vatten osv). 
	public void RuneInitializing(List<GameObject> RuneList, List<bool> RuneState, bool Team, string Type)
	{
		//Skapa en temporär runobjekt som vi använder för att initiata RuneList objekten. 
		GameObject Runetemp;
		Runetemp = Rune;
		for (int i = 0; i < 25; i++)
		{
			RuneList.Add(Instantiate(Runetemp));
			RuneState.Add(false);
		}
		float q = 0f;
		foreach (GameObject go in RuneList)
		{
			switch (Team)
			{
				case false:
					go.transform.position = new Vector3(-q/4 * Mathf.Cos(q / 2), 763, -q/4 * Mathf.Sin(q / 2) - 50 - 10);
					//go.SetActive(false); //Kan vara bra om man inte vill se objekten, men bra med att se objekten under skapelsen av runorna.
					q++;
					break;

				case true:
					go.transform.position = new Vector3(q/4 * Mathf.Cos(q / 2), 763, q/4 * Mathf.Sin(q / 2) - 50 + 10);
					q++;
					break;
			}
		}
	}
	//Skapar runorna och deras position.
	public void RuneCreation(bool Team, string Type)
	{
		//Kolla om Runorna är aktiva för teamet och om de är det så returnar vi så att vi inte skapar runor ovanpå varandra.
		if(Team && LeftTeamRuneActive)
		{
			return;
		}
		else if(!Team && RightTeamRuneActive) 
		{
			return;
		}
		//Om de inte är aktiva så sätter vi dem till aktiva och kallar på RunInitalizing funktionen vilket sätter upp runorna.
		if (Team)
		{
			RuneInitializing(FullRuneLeft, RuneStateLeft, Team, Type);
			LeftTeamRuneActive = true;
			Debug.Log("Vänster");
		}
		else if(!Team) 
		{
			RuneInitializing(FullRuneRight, RuneStateRight, Team, Type);
			RightTeamRuneActive = true;
			Debug.Log("Höger");
		}
		Debug.Log(Type);	
	}


	//Kollar om positionen av mus eller touch är inom räckhåll för runorna och tar bort dem ifall alla "points" har passerats.
	//Inargumenten är Vänster- eller Höger-RunListan, Vänster- eller Höger-RunStateListan
	//, Antalet paserade rune "points" för Vänster- eller Höger-Laget, Lagets State, Touch/mus postionen position.
	public void UpdateRune(ref List<GameObject> RuneList, ref List<bool> RuneState, ref int numOfTruePoints, ref bool teamActive, Vector3 TouchPos)
	{
		//Skippar loopen om runan inte är initiatad.
		if (RuneState.Count > 0)
		{
			//Används för att kolla om runan redan är förstörd. Kanske inte behövs nu
			//, använde den med ett tidigare system som kanske inte är nödvändigt nu. TODO: testa.
			bool destroyd = false;

			for (int i = 0; i < RuneList.Count; i++)
			{
				//Om avståndet mellan mus/touch och runornas "points" är mindre än i detta fall 1 och den runpositionens state != true så sätter vi
				//den till true och plussar antalet truePoints för runan med 1.
				if (Vector3.Distance(TouchPos, RuneList[i].transform.position) < 1.5 && !RuneState[i])
				{
					numOfTruePoints++;
					RuneState[i] = true;
					ParticleSystem.MainModule tempColorChanger = RuneList[i].GetComponent<ParticleSystem>().main;
					tempColorChanger.startColor = new ParticleSystem.MinMaxGradient(Color.red);
				}
			}
			//Om antalet TruePoints i runan är lika med antalet objekt i runan så tar vi först bort alla objekten och sedan sätter att deras
			//teams runa inte är aktiv och att destroyd är true., till sist så tar vi bort numOfTruePoints då de bör vara noll points som existerar
			//och därmed true. if satsen i slutet är nog onödig nu men användes tidigare. TODO: testa. 
			if (numOfTruePoints == RuneList.Count)
			{
				Debug.Log("Alla Runor är True!");
				for (int i = 0; i < RuneList.Count; i++)
				{
					Destroy(RuneList[i]);
				}
				while (RuneState.Count > 0)
				{
					RuneList.RemoveAt(0);
					RuneState.RemoveAt(0);
				}

				if (!destroyd && teamActive)
				{
					destroyd = true;
					teamActive = false;
				}
				numOfTruePoints = 0;
			}
		}
	}

	public void miniMapFunc(Vector3 touchPos)
	{
		if ((-29.2 > touchPos.z && touchPos.z > -34.61) && (-6.2 < touchPos.x && touchPos.x < -2.9))
		{
			//GameObject cloneLeft;
			if (cloneLeft == null) {
				cloneLeft = Instantiate(SpellPlacerLeft);
			}
			cloneLeft.transform.position = new Vector3(-12.2f + 7.8f * (touchPos.x + 6.2f), 763, -28 + 8.2f * (touchPos.z + 29.2f));
		}
		else
		{
			Destroy(cloneLeft);
		}
		if ((-71 < touchPos.z && touchPos.z < -65.6) && (3 < touchPos.x && touchPos.x < 6.5) )
		{
			if (cloneRight == null)
			{
				cloneRight = Instantiate(SpellPlacerRight);
			}
			Debug.Log(touchPos.z);
			cloneRight.transform.position = new Vector3(8*(touchPos.x - 4.675f),763,- 28 + 8.2f*(touchPos.z+65.6f) );
		}
		else
		{
			Destroy(cloneRight);			
		}
	}
}
