using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//진행도 확인 스크립트
public class msc_Progress : MonoBehaviour
{
    //정적할당
    public static msc_Progress instance;

    public bool[] switch_warpzone = new bool[32]; //포탈을 해금했는지 여부
    public bool[] switch_event = new bool[32]; //이벤트의 출현 여부

    void Awake()
    {
        instance = this;
    }
}
