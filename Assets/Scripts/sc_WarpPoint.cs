using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_WarpPoint : MonoBehaviour
{
    public int warppointnumber;

    void Start()
    {
        if (msc_Player.instance.warppointnumber == this.warppointnumber)
            msc_Player.instance.gameObject.transform.position = this.transform.position;
    }
}
