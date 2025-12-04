using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class sc_Portal : MonoBehaviour
{
    [Tooltip("이동할 씬 번호")]
    public int warpnumber; //이동할 방 번호
    [Tooltip("이동할 워프 포인트 번호")]
    public int warppointnumber; //이동할 위치

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player")
        {
            msc_Player.instance.warppointnumber = this.warppointnumber;
            SceneManager.LoadScene(warpnumber);
        }
    }
}
