using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_CastleBossDestroy : MonoBehaviour
{
    private msc_Camera thecamera;

    private Animator theanim;
    public ParticleSystem heartparticle;
    public ParticleSystem mirrorizeparticle;

    //
    public Transform heartpos;

    void Awake()
    {
        thecamera = FindObjectOfType<msc_Camera>();
        theanim = GetComponent<Animator>();
    }

    void Start()
    {
        //카메라 포커스
        thecamera.CameraSinematicMove(heartpos.position, 3f, false);
        Invoke("SoulFade", 3);
    }

    private void SoulFade()
    {
        thecamera.CameraSinematicMove(transform.position, 7f, true);
        theanim.SetBool("Soul", true);
    }

    public void HeartBreak()
    {
        msc_Sound.instance.SoundPlay(23);
        heartparticle.Play();
    }

    //파괴
    public void Mirrorize()
    {
        mirrorizeparticle.Play();
        msc_Sound.instance.SoundPlay(11);
        Invoke("Destroythis", 3);
    }

    private void Destroythis()
    {
        msc_ObjectData.instance.StockBlockTileOff(); //StockBlock 타일 비활성화
        Destroy(gameObject);
    }
}
