using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class DigitalCardHandler : MonoBehaviour
{
    public int MaxNumberOfCards = 3;

    private int LeftNumberOfCards;
    private int RightNumberOfCards;

    public GameObject CardPrefab;
    public GameObject canvas;

    private RectTransform rect;
    private float width;

    // Start is called before the first frame update
    void Start()
    {
        rect = CardPrefab.GetComponent<RectTransform>();
        width = rect.sizeDelta.x;

        LeftNumberOfCards = MaxNumberOfCards;
        RightNumberOfCards = MaxNumberOfCards;

        for (int i = 0; i < MaxNumberOfCards; i++)
        {
            GameObject card = Instantiate(CardPrefab, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 90)) as GameObject;
            card.transform.SetParent(canvas.transform);
            card.transform.localPosition = new Vector2(850, -460 + i * (width+10));
        }
        for (int i = 0; i < MaxNumberOfCards; i++)
        {
            GameObject card = Instantiate(CardPrefab, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, -90)) as GameObject;
            card.transform.SetParent(canvas.transform);
            card.transform.localPosition = new Vector2(-850, 460 + i * (-width - 10));
        }
    }

    // Update is called once per frame
    void Update()
    {
        foreach (Touch touch in Input.touches)
        {
            if (touch.phase == TouchPhase.Ended)
            {
                PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
                eventDataCurrentPosition.position = new Vector2(Input.GetTouch(0).position.x, Input.GetTouch(0).position.y);

                List<RaycastResult> results = new List<RaycastResult>();
                EventSystem.current.RaycastAll(eventDataCurrentPosition, results);
                if (results.Count > 0)
                {
                    if (results[0].gameObject.CompareTag("Digital Card"))
                    {
                        Debug.Log("Touching something");
                    }
                }

            }
            
        }
        
        Debug.Log(Input.touchCount);
    }
}
