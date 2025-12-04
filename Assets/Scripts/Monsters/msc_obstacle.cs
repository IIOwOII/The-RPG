using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class msc_obstacle : MonoBehaviour
{
    /*장애물에 공통적으로 적용되는 스크립트*/

    private msc_Player theplayer;

    public int thisdmg; //장애물이 주는 데미지
    public float dmgtiming; //장애물이 주는 데미지의 시간 간격
    private float dmgcurrenttiming;

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            dmgcurrenttiming += Time.deltaTime;
        }
    }

    void Awake()
    {
        theplayer = msc_Player.instance;
    }

    void Update()
    {
        //플레이어에게 데미지 부여
        if (dmgcurrenttiming >= dmgtiming)
        {
            dmgcurrenttiming = 0;
            theplayer.hp -= thisdmg;
        }
    }
}
