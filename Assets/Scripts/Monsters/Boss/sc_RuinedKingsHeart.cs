using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_RuinedKingsHeart : MonoBehaviour
{
    /*Ruined King의 본체 스크립트*/

    private msc_Player theplayer;
    private msc_Battle thebattle;
    public GameObject themainbody;

    public Transform hpbar;
    public GameObject slasheffect;

    //보스 스탯
    public int bosshp; //체력
    private float bossmaxhp; //최대 체력
    public int bossdmg; //보스가 주는 데미지
    public float dmgtiming; //보스가 주는 데미지의 시간 간격
    private float dmgcurrenttiming;
    public int bossexp; //보스가 주는 경험치

    void Awake()
    {
        theplayer = msc_Player.instance;
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        //보스 설정
        bossmaxhp = bosshp;
        msc_Screen.instance.BossPhase(2); //보스 넘버: 2
        hpbar = msc_Screen.instance.bosshpbar[0]; //보스 타입: 0
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Attack")
        {
            bosshp -= collision.gameObject.GetComponent<msc_Attack>().dmg;
            if (thebattle.slasheffectnumber <= 5)
                Instantiate(slasheffect, transform.position, Quaternion.identity);
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            dmgcurrenttiming += Time.deltaTime;
        }
        if (collision.gameObject.tag == "SpecialAttack")
        {
            bosshp -= collision.gameObject.GetComponent<msc_Attack>().dmg;
        }
    }

    void Update()
    {
        //사망
        if (bosshp <= 0)
        {
            theplayer.exp += bossexp; //경험치 증정
            msc_BGM.instance.BGMStop(); //BGM 정지
            msc_Screen.instance.BossDestroyed(); //보스 hpbar 정리
            //보스 처치 연출 (sc_RuinedKing으로 연계)
            themainbody.GetComponent<sc_RuinedKing>().BossHpZero();
        }

        //플레이어에게 데미지 부여
        if (dmgcurrenttiming >= dmgtiming)
        {
            dmgcurrenttiming = 0;
            theplayer.hp -= bossdmg;
        }

        //hp바 그래픽
        hpbar.localScale = new Vector3(bosshp / bossmaxhp, 1, 1);
    }
}
