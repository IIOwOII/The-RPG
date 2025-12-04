using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sc_Loading : MonoBehaviour
{
    msc_SaveLoad thesave;

    void Start()
    {
        //세이브 확인 및 로드
        thesave = FindObjectOfType<msc_SaveLoad>();
        thesave.DataLoad();
    }

    //초기 설정
    public void FirstSetting()
    {
        msc_Player.instance.level = 1;
        msc_Player.instance.hp = 500;
        msc_Player.instance.maxhp = 500;
        msc_Player.instance.mp = 100;
        msc_Player.instance.maxmp = 100;
        msc_Player.instance.exp = 0;
        msc_Player.instance.maxexp = 50;
        SceneManager.LoadScene(1); //튜토리얼 맵 이동
    }
}
