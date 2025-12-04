using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_EnemyAttack : MonoBehaviour
{
    /*범위 내에 들어올 시 특정 공격모션을 취하는 적 스크립트*/

    private msc_Enemy theenemy;
    private Animator theanim;

    private bool isattack;

    void Awake()
    {
        theenemy = GetComponent<msc_Enemy>();
        theanim = GetComponent<Animator>();
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player" && !isattack)
        {
            isattack = true;
            theanim.SetTrigger("Attack"); //공격 모션
            theenemy.enemydmg *= 2;
            Invoke("AttackOff", 2.5f);
        }
    }

    private void AttackOff()
    {
        theenemy.enemydmg /= 2;
        isattack = false;
    }
}
