using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class animationStateController : MonoBehaviour
{
    Animator animator;

    [SerializeField] AIlocomotion locomotion;
    [SerializeField] AI_combat combat;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

        if (locomotion.enemy)
        {
            animator.SetBool("isAttacking", true);

        } 
        
        else
        {
            animator.SetBool("isAttacking", false);
        }

        if(combat.health <= 5)
        {
            animator.SetBool("isDead", true);
        }
        
    }
}
