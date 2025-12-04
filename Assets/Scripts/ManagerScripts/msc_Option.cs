using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class msc_Option : MonoBehaviour
{
    /*옵션 스크립트(O키)*/

    private msc_BGM BGMAudio;
    private msc_Sound SEAudio;

    private int condition; //현 옵션상태(0: 옵션창, 1: 조작방법, 2: 볼륨조절, 3: 게임종료)
    private int optionindex;
    private int volumeoptionindex;
    public GameObject optionpanel;
    public Image[] options;
    public Text BGMtext;
    public Text SEtext;
    public Image volumeok;
    public Slider BGMvolumeslide;
    public Slider SEvolumeslide;
    public GameObject howtoplaypanel;
    public GameObject volumepanel;

    void Awake()
    {
        BGMAudio = msc_BGM.instance;
        SEAudio = msc_Sound.instance;
    }

    void OnEnable()
    {
        condition = 0;
        optionindex = 0;
        options[0].color = Color.red;
        options[1].color = Color.white;
        options[2].color = Color.white;
        msc_Player.instance.canmove = false;
    }

    void Update()
    {
        if (condition == 0) //옵션창
        {
            //옵션 종료
            if (Input.GetKeyDown(KeyCode.O))
            {
                msc_Sound.instance.SoundPlay(18);
                msc_Player.instance.canmove = true;
                gameObject.SetActive(false);
            }

            //메뉴 선택
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                options[optionindex].color = Color.white;
                msc_Sound.instance.SoundPlay(16);
                optionindex++;
                if (optionindex > 2)
                    optionindex -= 3;
                options[optionindex].color = Color.red;
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                options[optionindex].color = Color.white;
                msc_Sound.instance.SoundPlay(16);
                optionindex--;
                if (optionindex < 0)
                    optionindex += 3;
                options[optionindex].color = Color.red;
            }

            //메뉴 결정
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                msc_Sound.instance.SoundPlay(19);
                OptionSelect(optionindex);
            }
        }
        else if (condition == 1) //조작 방법
        {
            //확인
            if (Input.GetKeyDown(KeyCode.LeftControl))
            {
                msc_Sound.instance.SoundPlay(19);
                howtoplaypanel.SetActive(false);
                OptionInitialState();
            }
        }
        else if (condition == 2) //볼륨 조절
        {
            //BGM 볼륨 조정 중
            BGMAudio.isBGMvolumeadjust = true;

            //슬라이더 값 조정
            BGMvolumeslide.value = BGMAudio.BGMvolumemultiflier;
            SEvolumeslide.value = SEAudio.SEvolume;

            //볼륨 옵션 선택
            if (Input.GetKeyDown(KeyCode.DownArrow))
            {
                VolumePanelColorReset();
                msc_Sound.instance.SoundPlay(16);
                volumeoptionindex++;
                if (volumeoptionindex > 2)
                    volumeoptionindex -= 3;
                VolumePanelColorSet(volumeoptionindex);
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow))
            {
                VolumePanelColorReset();
                msc_Sound.instance.SoundPlay(16);
                volumeoptionindex--;
                if (volumeoptionindex < 0)
                    volumeoptionindex += 3;
                VolumePanelColorSet(volumeoptionindex);
            }

            //볼륨 조절
            if (volumeoptionindex == 0)
            {
                if (Input.GetKey(KeyCode.RightArrow))
                    BGMAudio.BGMvolumemultiflier += 0.01f;
                else if (Input.GetKey(KeyCode.LeftArrow))
                    BGMAudio.BGMvolumemultiflier -= 0.01f;
            }
            else if (volumeoptionindex == 1)
            {
                if (Input.GetKey(KeyCode.RightArrow))
                    SEAudio.SEvolume += 0.01f;
                else if (Input.GetKey(KeyCode.LeftArrow))
                    SEAudio.SEvolume -= 0.01f;
            }

            //확인
            if (Input.GetKeyDown(KeyCode.LeftControl) && volumeoptionindex == 2)
            {
                BGMAudio.isBGMvolumeadjust = false;
                msc_Sound.instance.SoundPlay(19);
                volumeoptionindex = 0;
                VolumePanelColorReset();
                VolumePanelColorSet(0);
                volumepanel.SetActive(false);
                OptionInitialState();
            }
        }
    }

    //볼륨 옵션 UI 색
    private void VolumePanelColorReset()
    {
        BGMtext.color = Color.white;
        SEtext.color = Color.white;
        volumeok.color = Color.white;
    }

    private void VolumePanelColorSet(int _index)
    {
        switch (_index)
        {
            case 0:
                BGMtext.color = Color.cyan;
                break;
            case 1:
                SEtext.color = Color.cyan;
                break;
            case 2:
                volumeok.color = Color.red;
                break;
        }
    }

    //옵션 선택 함수
    private void OptionSelect(int _index)
    {
        optionpanel.SetActive(false);
        condition = _index + 1;
        switch (_index)
        {
            case 0:
                howtoplaypanel.SetActive(true);
                break;
            case 1:
                volumepanel.SetActive(true);
                break;
            case 2:
                StartCoroutine(GameExitCoroutine());
                break;
        }
    }

    //옵션 창 상태로 되돌리기
    private void OptionInitialState()
    {
        optionpanel.SetActive(true);
        condition = 0;
        options[optionindex].color = Color.red;
    }

    //게임 종료
    private IEnumerator GameExitCoroutine()
    {
        msc_BGM.instance.BGMStop();
        msc_Screen.instance.FadeOut(0.02f);
        yield return new WaitForSeconds(2);
        Application.Quit();
    }
}
