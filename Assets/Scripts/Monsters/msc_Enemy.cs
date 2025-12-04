using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class msc_Enemy : MonoBehaviour
{
    /*적 개체에 공통적으로 적용되는 스크립트*/

    private msc_Battle thebattle;

    public Transform childlocation;
    public Transform hpbar;
    public GameObject slasheffect;
    private msc_Player theplayer;

    //스탯
    public int enemyhp; //체력
    private float enemymaxhp; //최대 체력
    public int enemydmg; //적이 주는 데미지
    public float dmgtiming; //적이 주는 데미지의 시간 간격
    private float dmgcurrenttiming;
    public int enemyexp; //적이 주는 경험치
    public float enemyspeed; //따라다니는 속도

    private Vector3 movedir; //플레이어 쪽 벡터

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Attack")
        {
            enemyhp -= collision.gameObject.GetComponent<msc_Attack>().dmg;
            if (thebattle.slasheffectnumber <= 5)
                Instantiate(slasheffect, transform.position, Quaternion.identity);
        }
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            dmgcurrenttiming += Time.deltaTime;
        }
        if (collision.gameObject.tag == "SpecialAttack")
        {
            enemyhp -= collision.gameObject.GetComponent<msc_Attack>().dmg;
        }
    }

    void Awake()
    {
        theplayer = msc_Player.instance;
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        enemymaxhp = enemyhp;
    }

    void Update()
    {
        //사망
        if (enemyhp <= 0)
        {
            theplayer.exp += enemyexp;
            Destroy(gameObject);
        }

        //플레이어에게 데미지 부여
        if (dmgcurrenttiming >= dmgtiming)
        {
            dmgcurrenttiming = 0;
            theplayer.hp -= enemydmg;
        }

        //hp바 그래픽
        hpbar.localScale = new Vector3(enemyhp / enemymaxhp, 1, 1);
    }

    void FixedUpdate()
    {
        //이동
        movedir = (theplayer.transform.position - this.transform.position).normalized;
        this.transform.Translate(movedir * enemyspeed);

        //벽충돌
        this.transform.position = childlocation.position;
        childlocation.localPosition = (Vector3.zero);
    }
}
