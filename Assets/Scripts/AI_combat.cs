using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_combat : MonoBehaviour
{ 

    public float health;
    public float maxHealth;
    public float baseDamage;
    public string elementType;
    public string team;
    public HealthBar healthBar;
    public float manaCost;
    [SerializeField] AIlocomotion locomotion;

    // Start is called before the first frame update
    void Start()
    {
        healthBar.SetMaxHealth(maxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if (locomotion.enemy && !IsInvoking("DealDamage"))
        {
            InvokeRepeating("DealDamage", 1f, 1f);
        }
        else if (IsInvoking("DealDamage") && !locomotion.enemy)
        {
            CancelInvoke("DealDamage");
        }

        if (health <= 0)
        {
            //locomotion.enemy.GetComponent<AIlocomotion>().enemy = null; // Stops the enemy from referencing destroyed object
            Destroy(this.gameObject);
        }
    }

    void DealDamage()
    {
        AI_combat enemyCombat;
        if (locomotion.enemy)
        {
            enemyCombat = locomotion.enemy.GetComponent<AI_combat>(); //Get enemy
            enemyCombat.health -= baseDamage; //Deal base damage to enemy
            enemyCombat.healthBar.SetHealth(enemyCombat.health);

            // Deal enemy damage depending on element type of both
            switch (elementType)
            {
                case "fire":
                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;

                case "water":

                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;

                case "earth":

                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;

                case "wind":

                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;

                case "nature":

                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;

                case "electric":

                    switch (enemyCombat.elementType)
                    {
                        case "fire":
                            enemyCombat.health -= 0;
                            break;

                        case "water":
                            enemyCombat.health -= 0;
                            break;

                        case "earth":
                            enemyCombat.health -= 0;
                            break;

                        case "wind":
                            enemyCombat.health -= 0;
                            break;

                        case "nature":
                            enemyCombat.health -= 0;
                            break;

                        case "electric":
                            enemyCombat.health -= 0;
                            break;
                    }

                    break;
            }
        }
    }
}
