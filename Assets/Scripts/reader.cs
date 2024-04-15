using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class reader : MonoBehaviour
{
    public TextAsset db;

    [System.Serializable]
    public class Card
    {
        public int index;
        public string type;
        public string name;
        public int health;
        public int mana;
        public int detectRange;
        public int baseDamage;
        public int movementspeed;
        public int attackSpeed;
        public int attackRange;
        public string team;
        public string personality;
        public bool spell;
        public int detectrange;
    }

    [System.Serializable]

    public class CardList
    {
        public Card[] Card;
    }

    public CardList newCardList = new();

    // Start is called before the first frame update
    void Start()
    {
        newCardList = JsonUtility.FromJson<CardList>(db.text);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
