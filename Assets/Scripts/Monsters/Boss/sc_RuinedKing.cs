using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_RuinedKing : MonoBehaviour
{
    /*Ruined King의 스크립트*/ //보스 넘버: 2

    private msc_Battle thebattle;
    private msc_Player theplayer;

    public GameObject slasheffect;
    public bool ischase; //플레이어를 따라가는지 여부

    //보스 스탯
    public int bossdmg; //보스가 주는 데미지
    public float dmgtiming; //보스가 주는 데미지의 시간 간격
    private float dmgcurrenttiming;
    public float bossspeed; //따라다니는 속도

    private int bosspattern; //보스 패턴 수
    private Vector3 movedir; //플레이어 쪽 벡터
    public GameObject[] bossskills; //보스 스킬

    //스킬 1 전용 딜레이
    private WaitForSeconds delay1;
    private WaitForSeconds delay2;
    private WaitForSeconds delay3;

    void Awake()
    {
        theplayer = msc_Player.instance;
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        delay1 = new WaitForSeconds(0.8f);
        delay2 = new WaitForSeconds(0.6f);
        delay3 = new WaitForSeconds(0.4f);

        //첫 등장
        bosspattern = 0;
        Invoke("Appear", 3f);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.tag == "Attack") && thebattle.slasheffectnumber <= 5)
            Instantiate(slasheffect, transform.position, Quaternion.identity);
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
            dmgcurrenttiming += Time.deltaTime;
    }

    void FixedUpdate()
    {
        //이동
        if (ischase)
        {
            movedir = (theplayer.transform.position - transform.position).normalized;
            transform.Translate(movedir * bossspeed);
        }
    }

    void Update()
    {
        //플레이어에게 데미지 부여
        if (dmgcurrenttiming >= dmgtiming)
        {
            dmgcurrenttiming = 0;
            theplayer.hp -= bossdmg;
        }
    }

    //사망 (sc_RuinedKingHeart에서 신호 전달받음)
    public void BossHpZero()
    {
        Instantiate(thebattle.bosses_destroyed[2], transform.position, transform.rotation); //보스 처치 연출
        Destroy(gameObject); //파괴
    }

    private void Appear()
    {
        bosspattern = 1;
        ischase = true;
        msc_Player.instance.canmove = true;
        Invoke("BGMOn", 1);
        Invoke("Think", 4);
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
                ischase = false;
                StartCoroutine(Skill1Coroutine());
                break;
            case 3: //스킬 2
                Instantiate(bossskills[1], theplayer.transform.position, Quaternion.identity);
                Invoke("Think", 4);
                break;
            default:
                Invoke("Think", 4);
                break;
        }
    }

    private IEnumerator Skill1Coroutine()
    {
        msc_Sound.instance.SoundPlay(21);
        yield return new WaitForSeconds(1);
        Instantiate(bossskills[0], transform.position + Vector3.up * 6, Quaternion.identity);
        yield return delay1;
        Instantiate(bossskills[0], transform.position + Vector3.left * 8, Quaternion.identity);
        yield return delay1;
        Instantiate(bossskills[0], transform.position + Vector3.right * 8, Quaternion.identity);
        yield return delay1;
        Instantiate(bossskills[0], transform.position + Vector3.up * 6, Quaternion.identity);
        yield return delay2;
        Instantiate(bossskills[0], transform.position + Vector3.left * 8, Quaternion.identity);
        yield return delay2;
        Instantiate(bossskills[0], transform.position + Vector3.right * 8, Quaternion.identity);
        yield return delay2;
        Instantiate(bossskills[0], transform.position + Vector3.up * 6, Quaternion.identity);
        yield return delay2;
        Instantiate(bossskills[0], transform.position + Vector3.left * 8, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.right * 8, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.up * 6, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.left * 8, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.right * 8, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.up * 6, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.left * 8, Quaternion.identity);
        yield return delay3;
        Instantiate(bossskills[0], transform.position + Vector3.right * 8, Quaternion.identity);
        yield return new WaitForSeconds(2);
        ischase = true;
        Invoke("Think", 4);
    }
}
