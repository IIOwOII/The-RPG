using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_BoundSetting : MonoBehaviour
{
    [Tooltip("바운드 내부의 StartPoint 값들과 일치시키기")]
    public int[] boundnumbers;
    private BoxCollider2D bound;
    private msc_Camera thecamera;

    void Awake()
    {
        bound = GetComponent<BoxCollider2D>();
        //CameraManager 스크립트 가진 객체(main camera) 찾기
        thecamera = FindObjectOfType<msc_Camera>();
    }

    void Start()
    {
        foreach (int bn in boundnumbers)
        {
            if (msc_Player.instance.warppointnumber == bn)
                thecamera.SetBound(bound); //SetBound 함수 호출
        }
    }
}
