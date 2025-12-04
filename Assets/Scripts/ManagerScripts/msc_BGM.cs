using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class msc_BGM : MonoBehaviour
{
    //정적할당
    public static msc_BGM instance;

    //음원
    public AudioClip[] clips;
    private AudioSource audioplayer;

    //음원 볼륨 계수
    public bool isBGMvolumeadjust;
    public float BGMvolumemultiflier;

    private int currenttrack;
    private WaitForSeconds interval;

    void Awake()
    {
        instance = this;
        audioplayer = GetComponent<AudioSource>();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void Start()
    {
        BGMvolumemultiflier = 1;
        interval = new WaitForSeconds(0.01f);
    }

    void Update()
    {
        //옵션에서 볼륨 조정 중
        if (isBGMvolumeadjust)
            audioplayer.volume = 1 * BGMvolumemultiflier;

        if (BGMvolumemultiflier > 1)
            BGMvolumemultiflier = 1;
        else if (BGMvolumemultiflier < 0)
            BGMvolumemultiflier = 0;
    }

    //Scene이 로드될 때마다 실행되는 함수
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        BGMSetting(scene.buildIndex);
        msc_Player.instance.roomnumber = scene.buildIndex;
    }

    //BGM 재생
    public void BGMPlay(int _track)
    {
        if (_track != currenttrack) //BGM이 다를 때
        {
            StopAllCoroutines();
            StartCoroutine(BGMChange(_track));
            currenttrack = _track;
        }
    }

    //BGM 즉각 재생
    public void BGMDirectPlay(int _track)
    {
        StopAllCoroutines();
        audioplayer.Stop();
        audioplayer.clip = clips[_track];
        audioplayer.volume = 1 * BGMvolumemultiflier;
        audioplayer.Play();
        currenttrack = _track;
    }

    //BGM 정지
    public void BGMStop()
    {
        StopAllCoroutines();
        currenttrack = 0;
        StartCoroutine(BGMStopCoroutine());
    }

    private IEnumerator BGMStopCoroutine()
    {
        //Fade Out
        while (audioplayer.volume > 0)
        {
            audioplayer.volume -= 0.01f;
            yield return interval;
        }

        audioplayer.Stop();
    }

    private IEnumerator BGMChange(int _track)
    {
        //Fade Out
        while (audioplayer.volume > 0)
        {
            audioplayer.volume -= 0.01f;
            yield return interval;
        }

        audioplayer.Stop();
        audioplayer.clip = clips[_track];
        audioplayer.Play();

        //Fade In
        while (audioplayer.volume < 1 * BGMvolumemultiflier)
        {
            audioplayer.volume += 0.01f;
            yield return interval;
        }
    }

    /*BGM*/
    public void BGMSetting(int _roomnumber)
    {
        switch (_roomnumber)
        {
            //Ambient
            case 1:
            case 22:
            case 35:
                BGMPlay(1);
                break;
            //Altar (제단)
            case 23:
            case 36:
                BGMPlay(8);
                break;
            //Roost (휴식처)
            case 4:
            case 10:
            case 15:
            case 19:
            case 28:
            case 34:
                BGMPlay(5);
                break;
            //초심자의 길
            case 2:
            case 3:
                BGMPlay(2);
                break;
            //모험가의 길
            case 6:
            case 7:
            case 8:
                BGMPlay(7);
                break;
            //정령의 숲
            case 16:
            case 17:
            case 20:
            case 21:
                BGMPlay(3);
                break;
            //고대의 성
            case 29:
            case 30:
            case 32:
            case 33:
                BGMPlay(6);
                break;
            //그 외
            default:
                BGMStop();
                break;
        }
    }
}
