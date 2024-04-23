using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class DigitalCardHandler : MonoBehaviour
{
    public int MaxNumberOfCards = 3;

    private int LeftNumberOfCards;
    private int RightNumberOfCards;

    // Tuple som innehåller kort GameObject och sitt id
    private List<(GameObject, int)> leftCards = new List<(GameObject, int)>();
    private List<(GameObject, int)> rightCards = new List<(GameObject, int)>();

    public GameObject CardPrefab;
    public GameObject canvas;

    private RectTransform rect;
    private float width;
    MonsterFunctionality spawner;

    // Start is called before the first frame update
    void Start()
    {
        spawner = FindObjectOfType<MonsterFunctionality>();
        LeftNumberOfCards = MaxNumberOfCards;
        RightNumberOfCards = MaxNumberOfCards;

        // Creates the initial cards for both teams
        CreateInitialCards();
    }

    // Update is called once per frame
    void Update()
    {
        HandleTouch();
    }

    void HandleTouch()
    {
        int touchCounter = 0;

        // Loops through all touch inputs and checks by raycasting if the touch interacts with any UI elements
        foreach (Touch touch in Input.touches)
        {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(Input.GetTouch(touchCounter).position.x, Input.GetTouch(touchCounter).position.y);

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

            touchCounter++;

            // Handle different touch-phases
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    for (int i = 0; i < results.Count; i++)
                    {
                        if (results[i].gameObject.CompareTag("Digital Card"))
                        {
                            RectTransform cardRect = results[i].gameObject.GetComponent<RectTransform>();
                            cardRect.localScale = new Vector2(1.2f, 1.2f);
                        }
                    }
                    break;
            }
        }
    }

    void CreateInitialCards()
    {
        rect = CardPrefab.GetComponent<RectTransform>();
        width = rect.sizeDelta.x;

        for (int i = 0; i < RightNumberOfCards; i++)
        {
            GameObject card = Instantiate(CardPrefab, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 90)) as GameObject;
            card.transform.SetParent(canvas.transform);
            card.transform.localPosition = new Vector2(850, -460 + i * (width + 10));
            int id = spawner.AssignRandomToDigitalCard(ref card); // Assigns a random card from the database to each card's text

            rightCards.Add((card, id));
        }
        for (int i = 0; i < LeftNumberOfCards; i++)
        {
            GameObject card = Instantiate(CardPrefab, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, -90)) as GameObject;
            card.transform.SetParent(canvas.transform);
            card.transform.localPosition = new Vector2(-850, 460 + i * (-width - 10));
            int id = spawner.AssignRandomToDigitalCard(ref card); // Assigns a random card from the database to each card's text

            leftCards.Add((card, id));
        }
    }

    void ReplaceCard(List<(GameObject, int)> cards, int index)
    {
        // Will run when a card of index has been placed from cards list. Card is then replaced and positioned in the correct position
    }
}
