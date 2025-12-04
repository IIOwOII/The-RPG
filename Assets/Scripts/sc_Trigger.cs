using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_Trigger : MonoBehaviour
{
    [Tooltip("100~:sys_Progress에 저장되는 이벤트")]
    public int triggernumber;
    public bool autoevent;
    msc_Event theevent;

    void Start()
    {
        theevent = FindObjectOfType<msc_Event>();

        //진행된 이벤트
        if (triggernumber >= 100)
        {
            if (msc_Progress.instance.switch_event[triggernumber - 100])
                gameObject.SetActive(false); //트리거 비활성화
        }

        //자동 이벤트
        if (autoevent)
        {
            theevent.EventPlay(triggernumber);
            this.enabled = false; //트리거 비활성화
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name == "Player" && !autoevent)
        {
            theevent.EventPlay(triggernumber);
            if (triggernumber >= 100)
                msc_Progress.instance.switch_event[triggernumber - 100] = true;
            gameObject.SetActive(false); //트리거 비활성화
        }
    }
}
