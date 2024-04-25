using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaSystem : MonoBehaviour
{
        public reader cardFetcher;    
        public float maxMana = 10;
        public float startingMana = 5;
        public float passiveManaRegen = 0.01f;

        public Slider manaBarP1;
        public Slider manaBarP2;
        public Text manaText2D_P1;
        public Text manaText2D_P2;

        public float currentManaP1;
        public float currentManaP2;

    // Start is called before the first frame update
    void Start()
    {
        currentManaP1 = startingMana;
        currentManaP2 = startingMana;
        UpdateManaUI();
        cardFetcher = FindObjectOfType<reader>();
    }

    // Update is called once per frame
    void Update()
    {
        RegenerateMana();
        
    }

    public void RegenerateMana() {
        if (currentManaP1 < maxMana) {

            currentManaP1 += passiveManaRegen;
            currentManaP1 = Mathf.Clamp(currentManaP1, 0f, maxMana);
            UpdateManaUI();
        }
        if(currentManaP2 < maxMana) {
            currentManaP2 += passiveManaRegen;
            currentManaP2 = Mathf.Clamp(currentManaP2, 0f, maxMana);
            UpdateManaUI();
        }
    }

    public void UpdateManaUI() {
        if (manaBarP1.value != null && manaBarP2.value != null) {
            manaBarP1.value = currentManaP1/maxMana;
            manaBarP2.value = currentManaP2/maxMana;
            
        }
        if (manaText2D_P1 != null) {
            manaText2D_P1.text = Mathf.Floor(currentManaP1).ToString() + " / " + maxMana;
            
            Debug.Log("Mana Updated P1");
        }
        if(manaText2D_P2 != null) {
            manaText2D_P2.text = Mathf.Floor(currentManaP2).ToString() + " / " + maxMana;
            Debug.Log("Mana Updated P2");
        }
    }
public bool cardAffordable(float cardCost, float currentMana) {
        return currentMana >= cardCost;
    }


    public void UseCard (float cardCost, float currentMana) {


        currentMana -= cardCost;
        currentMana = Mathf.Clamp(currentMana, 0f, maxMana);
        UpdateManaUI();
    }
}