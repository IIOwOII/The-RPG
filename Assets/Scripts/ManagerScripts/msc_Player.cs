using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class msc_Player : MonoBehaviour
{
    //정적할당
    public static msc_Player instance;

    //대입
    public Sprite[] playersprite;
    public GameObject weapon;
    public ParticleSystem theparticle;
    public GameObject slashedeffect;
    public int weaponatk;
    public GameObject attack;
    public GameObject[] skills;
    public GameObject[] skill3; //스킬 3을 위한 특수 창
    public Text playerleveltext;
    public Slider playerhpbar;
    public Text playerhptext;
    public Slider playermpbar;
    public Text playermptext;
    public Slider playerexpbar;
    public Text playerexptext;

    //스탯
    public int hp;
    public float maxhp;
    public int mp;
    public float maxmp;
    public int exp;
    public float maxexp;
    public int level;
    public int weaponnumber; //무기번호(저장용)

    //체력 변화 감지
    private int currenthp;

    //현재 위치
    public int roomnumber; //BGM 시스템이 씬로드 될때마다 대리 저장

    //게임 보조 UI
    public GameObject option;

    //스캔된 상호작용 물체
    GameObject scan_all; //모든 레이어
    GameObject scan_object; //11 레이어(오브젝트)
    GameObject scan_warpportal; //12 레이어(워프존 포탈)
    GameObject scan_door; //13 레이어(문)

    msc_Battle thebattle;
    Rigidbody2D rigid; //플레이어 몸체
    private SpriteRenderer thesprite; //플레이어 스프라이트
    public Vector3 movevector; //움직임 벡터
    float h; //좌우
    float v; //상하
    public float ag; //각도
    public bool canmove; //움직임 가능 여부
    public int warppointnumber; //이동할 위치

    void Awake()
    {
        instance = this;
        rigid = GetComponent<Rigidbody2D>();
        thebattle = FindObjectOfType<msc_Battle>();
        thesprite = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        currenthp = hp;
        canmove = true;
        playerleveltext.text = level.ToString();
    }

    void Update()
    {
        if (canmove)
        {
            //방향키 입력
            h = Input.GetAxisRaw("Horizontal");
            v = Input.GetAxisRaw("Vertical");

            //옵션 창(O)
            if (Input.GetKeyDown(KeyCode.O))
            {
                msc_Sound.instance.SoundPlay(17);
                option.SetActive(true);
            }

            //일반공격키 입력 (Space)
            if (Input.GetKeyDown(KeyCode.Space) && attack != null)
            {
                msc_Sound.instance.SoundPlay(1);
                Instantiate(attack, transform.position, weapon.transform.rotation);
            }
            //스킬 1 (Z)
            if (Input.GetKeyDown(KeyCode.Z) && (level > 10) && (mp >= 12) && thebattle.skillcooldown[0])
            {
                mp -= 12;
                msc_Sound.instance.SoundPlay(2);
                for (int i = 0; i < 5; i++)
                {
                    Instantiate(skills[1], transform.position, weapon.transform.rotation);
                }
                thebattle.skillcooldown[0] = false;
                thebattle.UseSkill(0, 3f);
            }
            //스킬 2 (X)
            if (Input.GetKeyDown(KeyCode.X) && (level > 20) && (mp >= 20) && thebattle.skillcooldown[1])
            {
                mp -= 20;
                msc_Sound.instance.SoundPlay(3);
                Instantiate(skills[2], transform.position, transform.rotation);
                thebattle.skillcooldown[1] = false;
                thebattle.UseSkill(1, 5f);
            }
            //스킬 3 (C)
            if (Input.GetKeyDown(KeyCode.C) && (level > 30) && (mp >= 35) && thebattle.skillcooldown[2])
            {
                mp -= 35;
                msc_Sound.instance.SoundPlay(4);
                Instantiate(skills[3], transform.position, transform.rotation);
                Instantiate(skill3[0], transform.position, transform.rotation);
                Instantiate(skill3[1], transform.position, transform.rotation);
                thebattle.skillcooldown[2] = false;
                thebattle.UseSkill(2, 2f);
            }
            //스킬 4 (V)
            if (Input.GetKeyDown(KeyCode.V) && (level > 40) && (mp >= 60) && thebattle.skillcooldown[3])
            {
                mp -= 60;
                msc_Sound.instance.SoundPlay(5);
                Instantiate(skills[4], transform.position, transform.rotation);
                hp += (int)(maxhp / 3);
                thebattle.skillcooldown[3] = false;
                thebattle.UseSkill(3, 20f);
            }
            //스킬 5 (A)
            if (Input.GetKeyDown(KeyCode.A) && (level > 50) && (mp >= 43) && thebattle.skillcooldown[4])
            {
                mp -= 43;
                msc_Sound.instance.SoundPlay(6);
                Instantiate(skills[0], transform.position, transform.rotation);
                thebattle.skillcooldown[4] = false;
                thebattle.UseSkill(4, 15f);
            }
            //스킬 6 (S)
            if (Input.GetKeyDown(KeyCode.S) && (level > 60) && (mp >= 66) && thebattle.skillcooldown[5])
            {
                mp -= 66;
                msc_Sound.instance.SoundPlay(8);
                Instantiate(skills[6], transform.position, transform.rotation);
                thebattle.skillcooldown[5] = false;
                thebattle.UseSkill(5, 30f);
            }
            //스킬 7 (D)
            if (Input.GetKeyDown(KeyCode.D) && (level > 70) && (mp >= 81) && thebattle.skillcooldown[6])
            {
                mp -= 81;
                msc_Sound.instance.SoundPlay(9);
                Instantiate(skills[7], transform.position, transform.rotation);
                thebattle.skillcooldown[6] = false;
                thebattle.UseSkill(6, 30f);
            }
        }
        else
        {
            h = 0;
            v = 0;
        }

        //hp와 mp 초과 방지
        if (hp > maxhp)
            hp = (int)maxhp;
        if (mp > maxmp)
            mp = (int)maxmp;

        //레벨 업
        if (exp >= maxexp)
        {
            exp = 0;
            LevelUp();
        }

        //플레이어 UI
        playerhpbar.value = hp / maxhp;
        playerhptext.text = hp + " / " + maxhp;
        playermpbar.value = mp / maxmp;
        playermptext.text = mp + " / " + maxmp;
        playerexpbar.value = exp / maxexp;
        playerexptext.text = exp + " / " + maxexp;

        //조사 액션 (LeftControl)
        if (Input.GetKeyDown(KeyCode.LeftControl) && scan_object != null) //오브젝트
        {
            msc_ObjectData.instance.Interaction(scan_object.GetComponent<sc_ObjectNumber>().objectnumber);
        }
        if (Input.GetKeyDown(KeyCode.LeftControl) && scan_warpportal != null) //워프존 포탈
        {
            int _portalnumber = scan_warpportal.GetComponent<sc_WarpZonePortal>().portalnumber;
            if (msc_Progress.instance.switch_warpzone[_portalnumber]) //포탈 활성화 시
            {
                //워프존 이동
            }
            else //포탈 비활성화 시
            {
                msc_Progress.instance.switch_warpzone[_portalnumber] = true;
                scan_warpportal.GetComponent<sc_WarpZonePortal>().WarpPortalActivation();
                msc_Dialog.instance.Notice("워프존 포탈 활성화");
            }
        }
        if (Input.GetKeyDown(KeyCode.LeftControl) && scan_door != null) //문
        {
            sc_Door scan_door_info = scan_door.GetComponent<sc_Door>();
            warppointnumber = scan_door_info.warppointnumber;
            msc_Sound.instance.SoundPlay(14);
            SceneManager.LoadScene(scan_door_info.warpnumber);
        }

        //피격 이펙트
        if (currenthp > hp)
        {
            if (thebattle.slashedeffectnumber <= 3)
                Instantiate(slashedeffect, transform.position, Quaternion.identity);
        }
        currenthp = hp;

        /*디버깅용*/
        if (Input.GetKeyDown(KeyCode.L))
            LevelUp();
    }

    void FixedUpdate()
    {
        //움직임
        if (h != 0 || v != 0)
        {
            movevector.Set(h * 0.1f, v * 0.1f, transform.position.z);
            transform.Translate(movevector);
        }

        //무기회전
        ag = Mathf.Atan2(movevector.y, movevector.x) * Mathf.Rad2Deg;
        weapon.transform.rotation = Quaternion.AngleAxis(ag + 90, Vector3.forward);

        //조사된 물체 저장
        RaycastHit2D rayhit = Physics2D.Raycast(rigid.position, movevector.normalized, 1f, 1<<11|1<<12|1<<13);
        if (rayhit.collider != null)
        {
            scan_all = rayhit.collider.gameObject;
            switch (scan_all.layer)
            {
                case 11: //오브젝트
                    scan_object = scan_all;
                    break;
                case 12: //워프존 포탈
                    scan_warpportal = scan_all;
                    break;
                case 13: //문
                    scan_door = scan_all;
                    break;
            }
        }
        else
        {
            scan_object = null;
            scan_warpportal = null;
            scan_door = null;
        }
    }

    //스킬5 후속 함수
    public void Skill5trigger()
    {
        msc_Sound.instance.SoundPlay(7);
        Instantiate(skills[5], transform.position, transform.rotation);
    }

    //레벨 업
    private void LevelUp()
    {
        theparticle.Play();
        msc_Sound.instance.SoundPlay(0);
        level++;
        playerleveltext.text = level.ToString();
        maxexp = Mathf.Round(maxexp * 1.08f);
        maxhp = Mathf.Round(maxhp * 1.02f);
        maxmp = Mathf.Round(maxmp * 1.02f);
        hp = (int)maxhp;
        mp = (int)maxmp;
        //스킬 해금
        if ((level % 10 == 1) && (10 < level) && (level < 90))
            thebattle.SkillOpen(level / 10);
    }

    //무기 바꾸기
    public void WeaponChange(int _weaponnumber)
    {
        weaponnumber = _weaponnumber; //무기 번호 저장
        weapon.GetComponent<SpriteRenderer>().sprite = thebattle.weapons[_weaponnumber]; //무기 이미지 변경
        weaponatk = thebattle.weaponatk[_weaponnumber]; //무기 공격력 변경
        attack = thebattle.attacks[_weaponnumber]; //일반 공격 변경
    }

    /*모습 바꾸기*/
    //정상화
    public void PlayerVisible()
    {
        thesprite.sprite = playersprite[0]; ////후에 물약상태, 분노상태에 따라 스프라이트 바꿀수있도록 수정하기
        weapon.GetComponent<SpriteRenderer>().sprite = thebattle.weapons[weaponnumber];
    }

    //완전 투명화
    public void PlayerInvisible()
    {
        thesprite.sprite = null;
        weapon.GetComponent<SpriteRenderer>().sprite = null;
    }
}
