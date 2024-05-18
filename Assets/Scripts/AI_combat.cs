using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class AI_combat : MonoBehaviour
{ 

    public float health;
    public float maxHealth;
    public float baseDamage;
    public string elementType;
    public string team;
    public HealthBar healthBar;
    public float manaCost;

    public bool inCombat = false;

    public float attackRange;
    public float attackCooldown = 1.0f;
    float lastAttackTime = 0.0f;


    // Start is called before the first frame update
    void Start()
    {
        maxHealth = health;
        healthBar.SetMaxHealth(maxHealth);
    }

    void ApplyDamage(float damage)
    {
        health -= damage;
        healthBar.SetHealth(health);

        // Deal enemy damage depending on element type of both
        switch (elementType)
        {
            case "fire":
                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;

            case "water":

                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;

            case "earth":

                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;

            case "wind":

                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;

            case "nature":

                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;

            case "electric":

                switch (elementType)
                {
                    case "fire":
                        health -= 0;
                        break;

                    case "water":
                        health -= 0;
                        break;

                    case "earth":
                        health -= 0;
                        break;

                    case "wind":
                        health -= 0;
                        break;

                    case "nature":
                        health -= 0;
                        break;

                    case "electric":
                        health -= 0;
                        break;
                }

                break;
        }

    }

    // Update is called once per frame
    void Update()
    {
        bool noEnemies = false;

        Collider[] hitColliders = Physics.OverlapSphere(transform.position, attackRange, LayerMask.GetMask("detectable"));

        foreach (var hitCollider in hitColliders)
        {
            if (hitCollider.gameObject != gameObject && hitCollider.gameObject.GetComponent<AI_combat>().team != team) // Avoids itself
            {
                inCombat = true;
                noEnemies = false;

                if (Time.time - lastAttackTime > attackCooldown)
                {
                    hitCollider.SendMessage("ApplyDamage", baseDamage);
                    lastAttackTime = Time.time;
                }
                break;
            }
            noEnemies = true; // If no enemies are found in loop
        }

        if (noEnemies)
        {
            inCombat = false;
        }

        if (health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

}
