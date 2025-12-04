using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class msc_Battle : MonoBehaviour
{
    public Sprite[] weapons; //무기 이미지
    public int[] weaponatk; //무기 공격력
    public GameObject[] attacks; //공격 모션 이미지

    //슬래쉬 이펙트 수
    public int slasheffectnumber = 0;
    public int slashedeffectnumber = 0;

    //적
    public GameObject[] enemies_field; //필드
    public GameObject[] enemies_spirit; //정령의 숲
    public GameObject[] enemies_castle; //고대의 성
    public GameObject[] enemies_snow; //침묵의 설산
    public GameObject[] enemies_factory; //미지의 공장
    public GameObject[] enemies_divine; //신성의 영역
    public GameObject[] enemies_time; //시간의 방

    //보스 처치 연출
    public GameObject[] bosses_destroyed;

    //플레이어 스킬 준비 여부
    public bool[] skillcooldown = new bool[9];

    //플레이어 스킬창
    public Image[] skillslot;
    public GameObject[] skillslotsprite;
    public Text[] skillslottext;

    void Start()
    {
        int playerlevel = msc_Player.instance.level;
        //스킬 해금
        if (playerlevel > 10)
        {
            for (int i = 0; (i < playerlevel / 10) && (i < 8); i++)
            {
                skillslotsprite[i].SetActive(true);
            }
        }
        //스킬 쿨다운 초기화
        for (int i = 0; i < 9; i++)
        {
            skillcooldown[i] = true;
        }
    }

    //스킬 쿨다운
    public void UseSkill(int _skillnum, float _skillcooltime)
    {
        StartCoroutine(UseSkillCoroutine(_skillnum, _skillcooltime));
    }

    private IEnumerator UseSkillCoroutine(int skillnumber, float skillfixcooltime)
    {
        float skillcooltime = skillfixcooltime;
        Color thecolor = new Color(0, 0, 0);
        float colorval;
        skillslot[skillnumber].color = thecolor;
        while (skillcooltime > 0)
        {
            skillslottext[skillnumber].text = Mathf.Ceil(skillcooltime).ToString();
            skillcooltime -= Time.deltaTime;
            colorval = 1 - (skillcooltime / skillfixcooltime);
            thecolor.r = colorval;
            thecolor.g = colorval;
            thecolor.b = colorval;
            skillslot[skillnumber].color = thecolor;
            yield return new WaitForFixedUpdate();
        }
        skillslottext[skillnumber].text = "";
        skillcooldown[skillnumber] = true;
    }

    //스킬 해금 알림
    public void SkillOpen(int quotient)
    {
        skillslotsprite[quotient - 1].SetActive(true); //스킬 이미지 보이기
        msc_Dialog.instance.Notice("새로운 기술을 터득했다.");
    }
}
