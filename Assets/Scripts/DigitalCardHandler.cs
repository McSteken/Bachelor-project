using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using static reader;

public class DigitalCardHandler : MonoBehaviour
{
    public int MaxNumberOfCards = 3;

    private int LeftNumberOfCards;
    private int RightNumberOfCards;

    // Tuple som innehåller kort GameObject och sitt id
    private List<(GameObject, int)> leftCards = new List<(GameObject, int)>();
    private List<(GameObject, int)> rightCards = new List<(GameObject, int)>();

    private GameObject leftSelectedCard;
    private GameObject rightSelectedCard;

    public GameObject CardPrefab;
    public GameObject canvas;

    private RectTransform rect;
    private float width;
    MonsterFunctionality spawner;
    private Camera cam;

    // Start is called before the first frame update
    void Start()
    {
        spawner = FindObjectOfType<MonsterFunctionality>();
        LeftNumberOfCards = MaxNumberOfCards;
        RightNumberOfCards = MaxNumberOfCards;
        cam = Camera.main;

        // Creates the initial cards for both teams if enabled
        if (PlayerPrefs.GetInt("digitalCards") == 1)
        {
            CreateInitialCards();
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Touch is handled only if digital Cards are enabled
        if (PlayerPrefs.GetInt("digitalCards") == 1)
        {
            HandleTouch();
        }
    }

    void HandleTouch()
    {
        // Loops through all touch inputs and checks by raycasting if the touch interacts with any UI elements
        foreach (Touch touch in Input.touches)
        {
            PointerEventData eventDataCurrentPosition = new PointerEventData(EventSystem.current);
            eventDataCurrentPosition.position = new Vector2(touch.position.x, touch.position.y);

            List<RaycastResult> results = new List<RaycastResult>();
            EventSystem.current.RaycastAll(eventDataCurrentPosition, results);

            // Handle different touch-phases
            switch (touch.phase)
            {
                case TouchPhase.Began:
                    for (int i = 0; i < results.Count; i++)
                    {
                        if (results[i].gameObject.CompareTag("Digital Card"))
                        {
                            // If left card is being touched
                            if (results[i].gameObject.transform.localPosition.x < 0 )
                            {
                                if (leftSelectedCard)
                                {
                                    RectTransform rect = leftSelectedCard.gameObject.GetComponent<RectTransform>();
                                    // Reset scale to 1
                                    rect.localScale = new Vector2(1.0f, 1.0f);
                                }
                                
                                leftSelectedCard = results[i].gameObject;
                                RectTransform cardRect = leftSelectedCard.GetComponent<RectTransform>();
                                cardRect.localScale = new Vector2(1.2f, 1.2f);
                            }
                            // If right card is being touched
                            else
                            {
                                if (rightSelectedCard)
                                {
                                    RectTransform rect = rightSelectedCard.gameObject.GetComponent<RectTransform>();
                                    // Reset scale to 1
                                    rect.localScale = new Vector2(1.0f, 1.0f);
                                }

                                rightSelectedCard = results[i].gameObject;
                                RectTransform cardRect = rightSelectedCard.GetComponent<RectTransform>();
                                cardRect.localScale = new Vector2(1.2f, 1.2f);
                            }
                        }
                    }
                    // Spawn selected character
                    if (results.Count == 0)
                    {
                        if (touch.position.x < Screen.width/2 && leftSelectedCard)
                        {
                            Debug.Log("Touching left side");
                            int index = leftCards.FindIndex(x => x.Item1 == leftSelectedCard);

                            Vector3 worldPostion = new Vector3();
                            // Calculates the worldposition from the screenspace
                            worldPostion = cam.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 814.0065f));
                            worldPostion.y = 40;

                            int spawnResult = spawner.spawnMonster(worldPostion, leftCards[index].Item2, "Left");
                            if (spawnResult == 1)
                            {
                                leftCards[index].Item1.SetActive(false);
                                leftSelectedCard = null; // Stops card from being spammed
                                ReplaceCard(ref leftCards, index);
                            }
                        }
                        else if(touch.position.x > Screen.width / 2 && rightSelectedCard)
                        {
                            Debug.Log("Touching right side");
                            int index = rightCards.FindIndex(x => x.Item1 == rightSelectedCard);

                            Vector3 worldPostion = new Vector3();
                            // Calculates the worldposition from the screenspace
                            worldPostion = cam.ScreenToWorldPoint(new Vector3(touch.position.x, touch.position.y, 814.0065f));
                            worldPostion.y = 40;

                            int spawnResult = spawner.spawnMonster(worldPostion, rightCards[index].Item2, "Right");
                            if (spawnResult == 1)
                            {
                                rightCards[index].Item1.SetActive(false);
                                rightSelectedCard = null; // Stops card from being spammed
                                ReplaceCard(ref rightCards, index);
                            }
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

    void ReplaceCard(ref List<(GameObject, int)> cardList, int index)
    {
        // Will run when a card of index has been placed from cards list. Card is then replaced and positioned in the correct position

        StartCoroutine(ReplaceCardWithDelay(cardList, index));

    }

    private IEnumerator ReplaceCardWithDelay(List<(GameObject, int)> cardList, int index)
    {
        // Wait for 1 second
        yield return new WaitForSeconds(1f);

        // Get the old card
        GameObject oldCard = cardList[index].Item1;

        // Creates a new card in the same position and rotation as the one being replaced
        GameObject newCard = Instantiate(CardPrefab, new Vector3(0, 0, 0), Quaternion.Euler(0, 0, 90)) as GameObject;
        newCard.transform.SetParent(canvas.transform);
        newCard.transform.localPosition = oldCard.transform.localPosition;
        newCard.transform.localRotation = oldCard.transform.localRotation;
        int id = spawner.AssignRandomToDigitalCard(ref newCard);

        // Destroys the old card and replaces it with the new one in the list
        Destroy(oldCard);
        cardList[index] = (newCard, id);
    }
}
