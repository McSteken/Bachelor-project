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

    void Start()
    {
		Effects = new List<GameObject>();
		TouchOrder = new List<int>();
		passed = false;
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
	// Update is called once per frame
	void Update()
    {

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
