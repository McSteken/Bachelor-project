using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ManaSystem : MonoBehaviour
{
        public reader cardFetcher;    
        public float maxMana = 10;
        public float startingMana = 5;
        public float passiveManaRegen = 1f;

        public float manaCost;

        public Slider manaBarP1;
        public Slider manaBarP2;
        public Text manaText2D_P1;
        public Text manaText2D_P2;

        public float currentManaLeft;
        public float currentManaRight;

    // Start is called before the first frame update
    void Start()
    {
        currentManaLeft = startingMana;
        currentManaRight = startingMana;
        UpdateManaUI();
        cardFetcher = FindObjectOfType<reader>();
    }

    // Update is called once per frame
    void Update()
    {
        RegenerateMana();
        
    }

    public void RegenerateMana() {
        if (currentManaLeft < maxMana) {

            currentManaLeft += passiveManaRegen * Time.deltaTime;
            currentManaLeft = Mathf.Clamp(currentManaLeft, 0f, maxMana);
            UpdateManaUI();
        }
        if(currentManaRight < maxMana) {
            currentManaRight += passiveManaRegen * Time.deltaTime;
            currentManaRight = Mathf.Clamp(currentManaRight, 0f, maxMana);
            UpdateManaUI();
        }
    }

    public void UpdateManaUI() {
        if (manaBarP1.value != null && manaBarP2.value != null) {
            manaBarP1.value = currentManaLeft/maxMana;
            manaBarP2.value = currentManaRight/maxMana;
            
        }
        if (manaText2D_P1 != null) {
            manaText2D_P1.text = Mathf.Floor(currentManaLeft).ToString() + " / " + maxMana;
            
        }
        if(manaText2D_P2 != null) {
            manaText2D_P2.text = Mathf.Floor(currentManaRight).ToString() + " / " + maxMana;
        }
    }
public bool cardAffordable(float cardCost, float currentMana) {
        return currentMana >= cardCost;
    }


    public void UseCard (float cardCost,ref float currentMana) {


        currentMana -= cardCost;
        currentMana = Mathf.Clamp(currentMana, 0f, maxMana);
        UpdateManaUI();
    }
}