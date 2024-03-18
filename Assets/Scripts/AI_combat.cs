using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_combat : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public float damage;

    [SerializeField] AIlocomotion locomotion;

    // Start is called before the first frame update
    void Start()
    {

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
            locomotion.enemy.GetComponent<AIlocomotion>().enemy = null; // Stops the enemy from referencing destroyed object
            Destroy(this.gameObject);
        }
    }

    void DealDamage()
    {
        locomotion.enemy.GetComponent<AI_combat>().health -= damage; // Deal damage to enemy
    }
}
