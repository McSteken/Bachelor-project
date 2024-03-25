using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookForPress : MonoBehaviour
{
    // Start is called before the first frame update
    public GameObject spawnObject;
	private List<GameObject> temp;

    void Start()
    {
		temp = new List<GameObject>();
	}
	
    // Update is called once per frame
    void Update()
    {

		
		if (Input.GetMouseButtonDown(0))
        {
			spawnObject.transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, -Camera.main.transform.position.z));
			GameObject clone;
			clone = Instantiate(spawnObject);
			
			temp.Add(clone);
			Debug.Log(temp[temp.Count-1]);
			
		}

        if (Input.GetMouseButtonUp(0) && GameObject.Find("MagiEffekt(Clone)") != null) 
        {

			Destroy(temp[temp.Count-1]);
			
		}
	}
}
