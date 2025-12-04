using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_RuinedKing_skill1 : MonoBehaviour
{
    private Animator theanim;
    private Rigidbody2D therigid;
    private bool ismove;
    private Vector2 movevector;

    void Awake()
    {
        theanim = GetComponent<Animator>();
        therigid = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        StartCoroutine(SkillCoroutine());
    }

    void FixedUpdate()
    {
        if (ismove)
            therigid.AddForce(movevector);
    }

    private IEnumerator SkillCoroutine()
    {
        yield return new WaitForSeconds(0.8f);
        Transform playerpos = msc_Player.instance.transform;
        movevector = new Vector2(playerpos.position.x - transform.position.x, playerpos.position.y - transform.position.y).normalized;
        theanim.SetBool("Turn", true);
        ismove = true;
    }

    public void SkillSound()
    {
        msc_Sound.instance.SoundPlay(22);
    }

    public void Destroythis()
    {
        Destroy(gameObject);
    }
}
