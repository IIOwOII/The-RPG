using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_SpiritBossDestroy : MonoBehaviour
{
    /*보스 Mirrorize*/

    private msc_Camera thecamera;

    private Animator theanim;
    public ParticleSystem theparticle;
    private bool isdestroy;

    void Awake()
    {
        theanim = GetComponent<Animator>();
        thecamera = FindObjectOfType<msc_Camera>();
    }

    void Start()
    {
        isdestroy = false;
        //카메라 포커스
        thecamera.CameraSinematicMove(transform.position, 7f, true);
    }

    void Update()
    {
        //데스 모션은 주로 3초
        if (theanim.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1 && !isdestroy)
        {
            StartCoroutine(Mirrorize());
            isdestroy = true;
            theanim.SetBool("isdestroyed", true);
        }
    }

    //파괴
    private IEnumerator Mirrorize()
    {
        theparticle.Play();
        msc_Sound.instance.SoundPlay(11);
        yield return new WaitForSeconds(4);
        msc_ObjectData.instance.StockBlockTileOff(); //StockBlock 타일 비활성화
        Destroy(gameObject);
    }
}
