using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class reader : MonoBehaviour
{
    public TextAsset db;

    [System.Serializable]
    public class Card
    {
        public string name;
        public string description;
        public string type;
        public int index;
        public string id;
        public int health;
        public int mana;
        public int range;
        public int movementspeed;
        public int attack;
    }

    [System.Serializable]

    public class CardList
    {
        public Card[] card;
    }

    public CardList myCardList = new();

    // Start is called before the first frame update
    void Start()
    {
        myCardList = JsonUtility.FromJson<CardList>(db.text);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
