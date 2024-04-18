using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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


	void Start()
    {
		Effects = new List<GameObject>();
		TouchOrder = new List<int>();
		passed = false;
		minimapPosRight = Vector3.zero;
		minimapPosLeft = Vector3.zero;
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
				Debug.Log("Hej");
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
		if ((-29.2 > touchPos.position.x && touchPos.position.x > -34.61) && (-6.2 < touchPos.position.y && touchPos.position.y < -2.9))
		{
			//GameObject cloneLeft;

			return new Vector3(-12.2f + 7.8f * (touchPos.position.y + 6.2f), 763, -28 + 8.2f * (touchPos.position.x + 29.2f));
		}
		if ((-71 < touchPos.position.x && touchPos.position.x < -65.6) && (3 < touchPos.position.y && touchPos.position.y < 6.5))
		{
			
			
			return new Vector3(8 * (touchPos.position.y - 4.675f), 763, -28 + 8.2f * (touchPos.position.x + 65.6f));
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
					spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
					GameObject clone;
					clone = Instantiate(spawnObject);
					
					Effects.Add(clone);
					TouchOrder.Add(touch.fingerId);

					break;

				case TouchPhase.Moved:
					MoveObject(touch);
					minimapPosRight = GetMiniMapPos(touch);
					minimapPosLeft = GetMiniMapPos(touch);
					if(minimapPosLeft != Vector3.zero)
					{
						temp.setPositions(minimapPosLeft);
					}
					if (minimapPosLeft != Vector3.zero)
					{
						temp.setPositions(minimapPosRight);
					}
					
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
