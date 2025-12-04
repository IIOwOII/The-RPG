using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//워프존 포탈
public class sc_WarpZonePortal : MonoBehaviour
{
    public int portalnumber; //포탈 고유번호

    void Start()
    {
        //워프존 포탈 활성화되어 있을 때
        if (msc_Progress.instance.switch_warpzone[portalnumber])
            WarpPortalActivation();
    }

    public void WarpPortalActivation()
    {
        Animator theanim;
        theanim = GetComponent<Animator>();
        theanim.SetBool("Activation", true);
    }
}
