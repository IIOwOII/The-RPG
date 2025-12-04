using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_FallenSpirit : MonoBehaviour
{
    /*FallenSpirit의 스크립트*/ //보스 넘버: 1

    private msc_Battle thebattle;
    private msc_Player theplayer;

    public Transform hpbar;
    public GameObject slasheffect;
    public bool ischase; //플레이어를 따라가는지 여부

    //보스 스탯
    public int bosshp; //체력
    private float bossmaxhp; //최대 체력
    public int bossdmg; //보스가 주는 데미지
    public float dmgtiming; //보스가 주는 데미지의 시간 간격
    private float dmgcurrenttiming;
    public int bossexp; //보스가 주는 경험치
    public float bossspeed; //따라다니는 속도

    private int bosspattern; //보스 패턴 수
    private Vector3 firstvec; //첫 등장 시 이동 장소
    private Vector3 movedir; //플레이어 쪽 벡터
    public GameObject[] bossskills; //보스 스킬

    void Awake()
    {
        theplayer = msc_Player.instance;
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        //보스 설정
        bossmaxhp = bosshp;
        msc_Screen.instance.BossPhase(1); //보스 넘버: 1
        hpbar = msc_Screen.instance.bosshpbar[0]; //보스 타입: 0

        //첫 등장
        bosspattern = 0;
        firstvec = new Vector3(0, 10, transform.position.z);
        Invoke("Appear", 5f);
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

    void FixedUpdate()
    {
        //패턴 0
        if (bosspattern == 0)
            transform.Translate((firstvec - transform.position).normalized * 0.05f);

        //이동
        if (ischase)
        {
            movedir = (theplayer.transform.position - transform.position).normalized;
            transform.Translate(movedir * bossspeed);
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
            Instantiate(thebattle.bosses_destroyed[1], transform.position, transform.rotation); //보스 처치 연출
            Destroy(gameObject); //파괴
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

    private void Appear()
    {
        bosspattern = 1;
        ischase = true;
        msc_Player.instance.canmove = true;
        Invoke("BGMOn", 1);
        InvokeRepeating("Think", 4f, 4f);
    }

    private void BGMOn()
    {
        msc_BGM.instance.BGMDirectPlay(4);
    }

    private void Think()
    {
        bosspattern = Random.Range(1, 4);
        Pattern(bosspattern);
    }

    private void Pattern(int _patternnumber)
    {
        switch (_patternnumber)
        {
            case 2: //스킬 1
                msc_Sound.instance.SoundPlay(4);
                Instantiate(bossskills[0], transform.position + Vector3.up * 4, transform.rotation);
                Instantiate(bossskills[0], transform.position + Vector3.down * 4, transform.rotation);
                Instantiate(bossskills[0], transform.position + Vector3.left * 4, transform.rotation);
                Instantiate(bossskills[0], transform.position + Vector3.right * 4, transform.rotation);
                break;
            case 3: //스킬 2
                msc_Sound.instance.SoundPlay(12);
                Instantiate(bossskills[1], transform.position, transform.rotation);
                break;
        }
    }
}
