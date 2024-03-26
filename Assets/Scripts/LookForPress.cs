using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookForPress : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject spawnObject;
	private List<GameObject> Effects;
	private List<int> TouchOrder;

    void Start()
    {
		Effects = new List<GameObject>();
		TouchOrder = new List<int>();
	}
	
    // Update is called once per frame
    void Update()
    {

		foreach (Touch touch in Input.touches)
		{
				if ((touch.phase == TouchPhase.Began))
				{
				
				spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
				GameObject clone;
				clone = Instantiate(spawnObject);
			
				Effects.Add(clone);
				TouchOrder.Add(touch.fingerId);
				//Debug.Log(touch.fingerId);

			}
				
				else if(touch.phase == TouchPhase.Ended) {
				for(int i = 0; i < TouchOrder.Count ; i++)
				{
					Debug.Log(TouchOrder.Count);
					if (TouchOrder.Count == 0)
					{
						break;
					}
					else if (touch.fingerId == TouchOrder[i])
					{
						Destroy(Effects[i]);
						Effects.RemoveAt(i);
						TouchOrder.RemoveAt(i);
					}
				}
				

				
				//Debug.Log(touch.fingerId);
				//Debug.Log(Input.touches.Length);
			}

		}

		/*if (Input.GetMouseButtonUp(0) && GameObject.Find("MagiEffekt(Clone)") != null) 
        {

			Destroy(Effects[Effects.Count-1]);
			
			
		}*/
	}
}
