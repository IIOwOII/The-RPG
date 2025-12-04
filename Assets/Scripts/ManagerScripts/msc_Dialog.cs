using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class msc_Dialog : MonoBehaviour
{
    //정적할당
    public static msc_Dialog instance;

    //대입
    public GameObject noticepanel;
    public Text noticetext;
    public GameObject mapnamepanel;
    public Text mapname;

    //대기 시간
    private WaitForSeconds sec3;

    //구역 번호
    private int areanumber;

    //임시 코루틴
    private IEnumerator thecoroutine;

    void Awake()
    {
        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        sec3 = new WaitForSeconds(3f);
    }

    //Scene이 로드될 때마다 실행되는 함수
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        MapCheck(scene.buildIndex);
    }

    //공지 표시
    public void Notice(string _noticetext)
    {
        StartCoroutine(NoticeCoroutine(_noticetext));
    }

    private IEnumerator NoticeCoroutine(string _noticetext)
    {
        noticepanel.SetActive(true);
        noticetext.text = _noticetext;
        yield return sec3;
        noticepanel.SetActive(false);
    }

    //구역 번호 지정
    private void MapCheck(int _roomnum)
    {
        switch (_roomnum)
        {
            case 2:
            case 3:
                if (areanumber != 1)
                {
                    areanumber = 1;
                    MapNameNotice("초심자의 길");
                }
                break;
            case 4:
                if (areanumber != 2)
                {
                    areanumber = 2;
                    MapNameNotice("초심자의 길-휴식처");
                }
                break;
            case 5:
                if (areanumber != 3)
                {
                    areanumber = 3;
                    MapNameNotice("첫번째 폐허");
                }
                break;
            case 6:
            case 7:
            case 8:
                if (areanumber != 4)
                {
                    areanumber = 4;
                    MapNameNotice("모험가의 길");
                }
                break;
            case 9:
                if (areanumber != 5)
                {
                    areanumber = 5;
                    MapNameNotice("두번째 폐허");
                }
                break;
            case 10:
                if (areanumber != 6)
                {
                    areanumber = 6;
                    MapNameNotice("두번째 폐허-휴식처");
                }
                break;
            case 11:
            case 12:
            case 13:
                if (areanumber != 7)
                {
                    areanumber = 7;
                    MapNameNotice("도전자의 길");
                }
                break;
            case 14:
                if (areanumber != 8)
                {
                    areanumber = 8;
                    MapNameNotice("세번째 폐허");
                }
                break;
            case 15:
                if (areanumber != 9)
                {
                    areanumber = 9;
                    MapNameNotice("세번째 폐허-휴식처");
                }
                break;
            case 16:
            case 17:
            case 20:
            case 21:
                if (areanumber != 10)
                {
                    areanumber = 10;
                    MapNameNotice("정령의 숲");
                }
                break;
            case 18:
                if (areanumber != 11)
                {
                    areanumber = 11;
                    MapNameNotice("정령의 흔적");
                }
                break;
            case 19:
                if (areanumber != 12)
                {
                    areanumber = 12;
                    MapNameNotice("정령의 흔적-휴식처");
                }
                break;
            case 22:
                if (areanumber != 13)
                {
                    areanumber = 13;
                    MapNameNotice("환상의 장소");
                }
                break;
            case 23:
                if (areanumber != 14)
                {
                    areanumber = 14;
                    MapNameNotice("환상의 제단");
                }
                break;
            case 24:
                if (areanumber != -1)
                {
                    areanumber = -1;
                    MapNameNotice("워프존");
                }
                break;
            case 25:
            case 26:
                if (areanumber != 15)
                {
                    areanumber = 15;
                    MapNameNotice("샛길");
                }
                break;
            case 27:
                if (areanumber != 16)
                {
                    areanumber = 16;
                    MapNameNotice("고대의 성 앞");
                }
                break;
            case 28:
                if (areanumber != 17)
                {
                    areanumber = 17;
                    MapNameNotice("고대의 성 앞-휴식처");
                }
                break;
            case 29:
                if (areanumber != 18)
                {
                    areanumber = 18;
                    MapNameNotice("고대의 성 1층");
                }
                break;
            case 30:
            case 31:
                if (areanumber != 19)
                {
                    areanumber = 19;
                    MapNameNotice("고대의 성 2층");
                }
                break;
            case 32:
                if (areanumber != 20)
                {
                    areanumber = 20;
                    MapNameNotice("고대의 성 3층");
                }
                break;
            case 33:
                if (areanumber != 21)
                {
                    areanumber = 21;
                    MapNameNotice("고대의 성 4층");
                }
                break;
            case 34:
                if (areanumber != 22)
                {
                    areanumber = 22;
                    MapNameNotice("고대의 성 4층-휴식처");
                }
                break;
            case 35:
                if (areanumber != 23)
                {
                    areanumber = 23;
                    MapNameNotice("추억의 왕좌");
                }
                break;
            case 36:
                if (areanumber != 24)
                {
                    areanumber = 24;
                    MapNameNotice("추억의 제단");
                }
                break;
        }
    }

    //맵 이름 표시
    private void MapNameNotice(string _mapname)
    {
        if (thecoroutine != null) //코루틴 중복 방지
            StopCoroutine(thecoroutine);
        thecoroutine = MapNameNoticeCoroutine(_mapname);
        StartCoroutine(thecoroutine);
    }

    private IEnumerator MapNameNoticeCoroutine(string _mapname)
    {
        mapnamepanel.SetActive(true);
        mapname.text = _mapname;
        yield return sec3;
        mapnamepanel.SetActive(false);
    }
}
