using System;
using System.Collections.Generic;
using UnityEngine;


public class LookForPress : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject spawnObject;
	public List<GameObject> Effects;
	public List<int> TouchOrder;
	private bool passed;
	public Camera Camera;
	private Vector3 minimapPosRight;
	private Vector3 minimapPosLeft;
	private RuneMaker RuneMakerReader;
	private GameObject cloneLeft;
	private GameObject cloneRight;
	public GameObject SpellPlacerLeft;
	public GameObject SpellPlacerRight;
	private List<GameObject> SpellPlacerList;
	private List<int> SpellListID;



	void Start()
    {
		Effects = new List<GameObject>();
		TouchOrder = new List<int>();
		passed = false;
		minimapPosRight = Vector3.zero;
		minimapPosLeft = Vector3.zero;
		RuneMakerReader = GameObject.FindObjectOfType(typeof(RuneMaker)) as RuneMaker;
		SpellPlacerLeft.SetActive(true);
		SpellPlacerRight.SetActive(true);
		SpellPlacerList = new List<GameObject>();
		SpellListID = new List<int>();

	}
	public double DistanceCalc(Vector3 x, Vector3 y)
	{
		Vector3 distanceVec = x-y;
		double distance = Math.Sqrt(distanceVec.magnitude);
		return distance;
	}
	public void ObjectTargetCheck(Touch touch)
	{

		

		if ((DistanceCalc(Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 40)), Camera.main.ScreenToWorldPoint(new Vector3(500, 500, 40))) ) < 2 )
			{
				passed = true;
			}
		
		
	}
	
	public void MoveObject(Touch touch)
	{
		for(int i = 0; i < TouchOrder.Count; i++) {
			
			if (TouchOrder[i] == touch.fingerId)
			{
				

				Effects[i].transform.position = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 40));
				
			}

		}
		
		
	}
	public Vector3 GetMiniMapPos(Touch touchPos)
	{
		int xRightMin = 1640;
		int xRightMax = 1880;
		int yRightMin = 670;
		int yRightMax = 820;
		int xLeftMin = 43;
		int xLeftMax = 275;
		int yLeftMin = 264;
		int yLeftMax = 414;
		for (int i = 0; i < TouchOrder.Count; i++)
		{

			if (TouchOrder[i] == touchPos.fingerId)
			{
				//Höger karta
				if ((xRightMax > touchPos.position.x && touchPos.position.x > xRightMin) && (yRightMin < touchPos.position.y && touchPos.position.y < yRightMax))
				{
					//GameObject cloneLeft;
					if (cloneRight == null)
					{
						cloneRight = Instantiate(SpellPlacerRight);
						SpellPlacerList.Add(cloneRight);
						SpellListID.Add(touchPos.fingerId);
					}
			
					cloneRight.transform.position = new Vector3(-12.2f + 0.175f * (touchPos.position.y - yRightMin), 763, -28 - 0.19f * (touchPos.position.x - xRightMin));

					return new Vector3(-12.2f + 0.175f * (touchPos.position.y - yRightMin), 763, -28 - 0.19f * (touchPos.position.x - xRightMin));
				}
				else if(touchPos.position.x > 965) { 
					for(int t = 0; t<SpellListID.Count;t++){
						if (SpellListID[t] == touchPos.fingerId)
						{
							Destroy(SpellPlacerList[t]);
							SpellListID.RemoveAt(t);
							SpellPlacerList.RemoveAt(t);

						}
					
					
					}
					
				}
				//Vänster karta
				else if ((xLeftMax > touchPos.position.x && touchPos.position.x > xLeftMin) && (yLeftMin < touchPos.position.y && touchPos.position.y < yLeftMax))
				{

					if (cloneLeft == null)
					{

						cloneLeft = Instantiate(SpellPlacerLeft);
						SpellPlacerList.Add(cloneLeft);
						SpellListID.Add(touchPos.fingerId);
					}

					cloneLeft.transform.position = new Vector3(-12.2f + 0.175f * (touchPos.position.y - yLeftMin), 763, -28 - 0.19f * (touchPos.position.x - xLeftMin));

					return new Vector3(-12.2f + 0.175f * (touchPos.position.y - yLeftMin), 763, -28 - 0.19f * (touchPos.position.x - xLeftMin));
				}
				else if(touchPos.position.x < 965)
				{

					for (int t = 0; t < SpellListID.Count; t++)
					{
						if (SpellListID[t] == touchPos.fingerId)
						{
							Destroy(SpellPlacerList[t]);
							SpellListID.RemoveAt(t);
							SpellPlacerList.RemoveAt(t);
						}

					}
				}
				

			}
			
		}
		return new Vector3(0, 0, 0);

	}

	// Update is called once per frame
	void Update()
    {
		SpawnRune temp = GameObject.FindObjectOfType(typeof(SpawnRune)) as SpawnRune;
		

		foreach (Touch touch in Input.touches)
		{
			switch (touch.phase)
			{

				case TouchPhase.Began:
					
					spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, -Camera.main.transform.position.z));
					//spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
					GameObject clone;
					clone = Instantiate(spawnObject);
					
					Effects.Add(clone);
					TouchOrder.Add(touch.fingerId);

					break;

				case TouchPhase.Moved:
					MoveObject(touch);
					if(touch.position.x < 965)
					{
						minimapPosLeft = GetMiniMapPos(touch);
					}
					else if(touch.position.x > 965)
					{
						minimapPosRight = GetMiniMapPos(touch);
					}
					
					
					if(minimapPosLeft != Vector3.zero)
					{
						temp.setPositionLeft(minimapPosLeft);
					}
					if (minimapPosRight != Vector3.zero)
					{
						temp.setPositionRight(minimapPosRight);
					}
					RuneMakerReader.UpdateRune(ref RuneMakerReader.FullRuneRight, ref RuneMakerReader.RuneStateRight, ref RuneMakerReader.numberOfTruePointsRight, ref RuneMakerReader.RightTeamRuneActive, spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, -Camera.main.transform.position.z)));
					RuneMakerReader.UpdateRune(ref RuneMakerReader.FullRuneLeft, ref RuneMakerReader.RuneStateLeft, ref RuneMakerReader.numberOfTruePointsLeft, ref RuneMakerReader.LeftTeamRuneActive, spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, -Camera.main.transform.position.z)));
					RuneMakerReader.miniMapFunc(touch.position);
					ObjectTargetCheck(touch);
					break;
				
				
				case TouchPhase.Ended:
					for (int i = 0; i < TouchOrder.Count; i++)
					{

						if (TouchOrder.Count == 0)
						{
							break;
						}

						else if (touch.fingerId == TouchOrder[i])
						{
							for (int t = 0; t < SpellListID.Count; t++)
							{
								if (SpellListID[t] == touch.fingerId)
								{
									Destroy(SpellPlacerList[t]);
									SpellListID.RemoveAt(t);
									SpellPlacerList.RemoveAt(t);
								}

							}
							Destroy(Effects[i], 2);
							Effects.RemoveAt(i);
							TouchOrder.RemoveAt(i);
						}
					}
					break;
			}/*
			if ((touch.phase == TouchPhase.Began))
				{
				
				spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, -Camera.main.transform.position.z));
				GameObject clone;
				clone = Instantiate(spawnObject);
			
				Effects.Add(clone);
				TouchOrder.Add(touch.fingerId);
				//Debug.Log(touch.fingerId);

				}
				



			else if (touch.phase == TouchPhase.Ended) {
				for(int i = 0; i < TouchOrder.Count ; i++)
				{
					
					if (TouchOrder.Count == 0)
					{
						break;
					}

					else if (touch.fingerId == TouchOrder[i])
					{
						Destroy(Effects[i],2);
						Effects.RemoveAt(i);
						TouchOrder.RemoveAt(i);
					}
				}
			}
			else if (touch.phase == TouchPhase.Moved)
				{
					MoveObject(touch);
					ObjectTargetCheck(touch);
				}


				//Debug.Log(touch.fingerId);
				//Debug.Log(Input.touches.Length);
			}
			*/

		}

		
	}
}
