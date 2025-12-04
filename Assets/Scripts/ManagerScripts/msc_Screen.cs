using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class msc_Screen : MonoBehaviour
{
    //정적할당
    public static msc_Screen instance;

    //대입
    public GameObject loadingeffect;
    public GameObject bossstatus;
    public Image bossimageobject;
    public Transform[] bosshpbar;
    public Sprite[] bossimages;

    public bool ismoveeffect; //맵 이동 효과 여부
    Image screen;
    Color color;
    IEnumerator coroutine;
    WaitForSeconds delay;

    void Awake()
    {
        instance = this;
        screen = GetComponent<Image>();
        ismoveeffect = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        color = screen.color;
    }

    //Scene이 로드될 때마다 실행되는 함수
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (ismoveeffect)
            MovementEffect();
    }

    //로딩 이펙트 제어
    public void LoadingEffect(bool _active)
    {
        loadingeffect.SetActive(_active);
    }

    //페이드 아웃
    public void FadeOut(float _fadetime)
    {
        StartCoroutine(IEFadeOut(_fadetime));
    }

    private IEnumerator IEFadeOut(float _fadetime)
    {
        delay = new WaitForSeconds(_fadetime);
        while (color.a < 1f)
        {
            color.a += 0.01f;
            screen.color = color;
            yield return delay;
        }
    }

    //페이드 인
    public void FadeIn(float _fadetime)
    {
        StartCoroutine(IEFadeIn(_fadetime));
    }

    private IEnumerator IEFadeIn(float _fadetime)
    {
        delay = new WaitForSeconds(_fadetime);
        while (color.a > 0f)
        {
            color.a -= 0.01f;
            screen.color = color;
            yield return delay;
        }
    }

    //맵 이동 효과
    public void MovementEffect()
    {
        color.a = 1f;
        screen.color = color;
        FadeIn(0.01f);
    }

    private int bosstype; //BossPhase에 쓰일 보스 타입 변수

    //Boss전 돌입
    public void BossPhase(int _bossnum)
    {
        bossstatus.SetActive(true);
        bossimageobject.sprite = bossimages[_bossnum];
    }

    public void BossDestroyed()
    {
        bossstatus.SetActive(false);
    }
}
