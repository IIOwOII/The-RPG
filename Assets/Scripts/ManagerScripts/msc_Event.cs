using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class msc_Event : MonoBehaviour
{
    msc_Camera thecamera;
    msc_Battle thebattle;
    WaitForSeconds interval; //0.01초
    WaitForSeconds longinterval; //1초

    void Awake()
    {
        thecamera = FindObjectOfType<msc_Camera>();
        thebattle = GetComponent<msc_Battle>();
    }

    void Start()
    {
        interval = new WaitForSeconds(0.01f);
        longinterval = new WaitForSeconds(1f);
    }

    public void EventPlay(int _eventnumber)
    {
        switch (_eventnumber)
        {
            case 1: //튜토리얼1
                msc_Screen.instance.LoadingEffect(false);
                msc_Screen.instance.FadeIn(0.01f);
                StartCoroutine(tutorial1());
                break;
            case 2: //튜토리얼2
                Destroy(GameObject.Find("obj_knife"));
                msc_Player.instance.WeaponChange(0);
                StartCoroutine(tutorial2());
                msc_Screen.instance.ismoveeffect = true; //맵 전환 효과 On
                //추후 수정
                break;

            //통상 이벤트
            case 10: //38보트
                StartCoroutine(Event10());
                break;
            case 11: //39보트
                StartCoroutine(Event11());
                break;

            //sys_Progress에 저장되는 이벤트
            case 100: //Fallen Spirit 보스전
                msc_BGM.instance.BGMStop();
                thecamera.CameraSinematicMove(new Vector3(0, 11, thecamera.transform.position.z), 5f, true);
                Instantiate(thebattle.enemies_spirit[7], new Vector3(0, 23, 0), Quaternion.identity);
                break;
            case 101: //Ruined King 보스전
                msc_BGM.instance.BGMStop();
                thecamera.CameraSinematicMove(new Vector3(0, 8, thecamera.transform.position.z), 3f, true);
                Instantiate(thebattle.enemies_castle[6], new Vector3(0, 8, 0), Quaternion.identity);
                break;
        }
    }

    private IEnumerator tutorial1()
    {
        msc_Player.instance.canmove = false;
        WaitForSeconds waittime = new WaitForSeconds(3f);
        Text tutotext = GameObject.Find("TutoText").GetComponent<Text>();
        yield return waittime;
        tutotext.text = "당신은 거울 속에서 태어났습니다";
        yield return StartCoroutine(TextFade(tutotext));
        tutotext.text = "앞에 있는 검을 들어 자신을 증명하세요";
        yield return StartCoroutine(TextFade(tutotext));
        msc_Player.instance.canmove = true;
    }

    private IEnumerator tutorial2()
    {
        Text tutotext = GameObject.Find("TutoText").GetComponent<Text>();
        yield return longinterval;
        tutotext.text = "꼭 기억하세요";
        yield return StartCoroutine(TextFade(tutotext));
        tutotext.text = "이곳은 그저 무한한 세계";
        yield return StartCoroutine(TextFade(tutotext));
        tutotext.text = "사명과 목적지 또한 없는 세계";
        yield return StartCoroutine(TextFade(tutotext));
        tutotext.text = "자, 이제 앞에 있는 문으로...";
        yield return StartCoroutine(TextFade(tutotext));
        StartCoroutine(mirrordooropen());
    }

    private IEnumerator mirrordooropen()
    {
        SpriteRenderer mirrordoorsprite = GameObject.Find("obj_mirrordoor").GetComponent<SpriteRenderer>();
        Color mirrordoorcolor = mirrordoorsprite.color;
        //거울문 페이드인
        while (mirrordoorcolor.a < 1)
        {
            mirrordoorcolor.a += 0.01f;
            mirrordoorsprite.color = mirrordoorcolor;
            yield return interval;
        }
        GameObject.Find("obj_mirrordoor").GetComponent<BoxCollider2D>().enabled = true;
    }

    //텍스트 효과
    private IEnumerator TextFade(Text _text)
    {
        Color textcolor = _text.color;
        //텍스트 페이드인
        while (textcolor.a < 1)
        {
            textcolor.a += 0.01f;
            _text.color = textcolor;
            yield return interval;
        }
        yield return longinterval;
        //텍스트 페이드아웃
        while (textcolor.a > 0)
        {
            textcolor.a -= 0.01f;
            _text.color = textcolor;
            yield return interval;
        }
        yield return longinterval;
    }

    //이벤트 코루틴
    private IEnumerator Event10()
    {
        sc_Boat theboat;
        theboat = FindObjectOfType<sc_Boat>();
        msc_Player.instance.PlayerInvisible();
        thecamera.CameraSinematicMove(new Vector3(-7.5f, 2, thecamera.transform.position.z), 3f, false);
        theboat.BoatChange(1);
        theboat.DownSail();
        yield return new WaitForSeconds(1.5f);
        msc_Screen.instance.FadeOut(0.015f);
        yield return new WaitForSeconds(1.5f);
        msc_Player.instance.warppointnumber = 78;
        theboat = null;
        SceneManager.LoadScene(39);
        thecamera.transform.position = new Vector3(0.5f, 10.5f, thecamera.transform.position.z);
        theboat = FindObjectOfType<sc_Boat>();
        theboat.transform.position = new Vector3(0.5f, 20, 0);
        theboat.BoatChange(1);
        theboat.DownDock(new Vector3(0.5f, 10.5f, 0));
        yield return new WaitForSeconds(3);
        msc_Screen.instance.FadeOut(0.01f);
        yield return new WaitForSeconds(1);
        msc_Player.instance.PlayerVisible();
        theboat.BoatChange(0);
        theboat.transform.position = new Vector3(0.5f, 10.5f, 0);
        theboat.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        msc_Screen.instance.FadeIn(0.01f);
        thecamera.CameraSinematicMove(msc_Player.instance.transform.position, 1f, true);
    }

    private IEnumerator Event11()
    {
        sc_Boat theboat;
        theboat = FindObjectOfType<sc_Boat>();
        msc_Player.instance.PlayerInvisible();
        thecamera.CameraSinematicMove(new Vector3(0.5f, 10.5f, thecamera.transform.position.z), 3f, false);
        theboat.BoatChange(1);
        theboat.UpSail();
        yield return new WaitForSeconds(1.5f);
        msc_Screen.instance.FadeOut(0.015f);
        yield return new WaitForSeconds(1.5f);
        msc_Player.instance.warppointnumber = 77;
        theboat = null;
        SceneManager.LoadScene(38);
        thecamera.transform.position = new Vector3(-7.5f, 2, thecamera.transform.position.z);
        theboat = FindObjectOfType<sc_Boat>();
        theboat.transform.position = new Vector3(-7.5f, -10, 0);
        theboat.BoatChange(1);
        theboat.UpDock(new Vector3(-7.5f, 1.5f, 0));
        yield return new WaitForSeconds(3);
        msc_Screen.instance.FadeOut(0.01f);
        yield return new WaitForSeconds(1);
        msc_Player.instance.PlayerVisible();
        theboat.BoatChange(0);
        theboat.transform.position = new Vector3(-7.5f, 1.5f, 0);
        theboat.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        msc_Screen.instance.FadeIn(0.01f);
        thecamera.CameraSinematicMove(msc_Player.instance.transform.position, 1f, true);
    }
}
