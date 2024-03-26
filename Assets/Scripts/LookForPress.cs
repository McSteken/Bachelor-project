using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookForPress : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject spawnObject;
	private List<GameObject> Effects;

    void Start()
    {
		Effects = new List<GameObject>();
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
				Debug.Log(touch.fingerId);

			}
				
				else if(touch.phase == TouchPhase.Ended) {
				
				Destroy(Effects[touch.fingerId]);
				Effects.Remove(Effects[touch.fingerId]);
				for (int i = touch.fingerId; i < Input.touches.Length - 1; i++)
				{
					if(i == Input.touches.Length - 1)
					{
						break;
					}
					Input.touches[i].fingerId = i-1;
				}
				Debug.Log(Effects.Count);
			}

		}

		if (Input.GetMouseButtonUp(0) && GameObject.Find("MagiEffekt(Clone)") != null) 
        {

			Destroy(Effects[Effects.Count-1]);
			
			
		}
	}
}
