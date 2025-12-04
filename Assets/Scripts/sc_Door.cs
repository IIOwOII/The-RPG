using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_Door : MonoBehaviour
{
    [Tooltip("이동할 씬 번호")]
    public int warpnumber; //이동할 방 번호
    [Tooltip("이동할 워프 포인트 번호")]
    public int warppointnumber; //이동할 위치

    //추후 비밀문 기능까지 추가
}
