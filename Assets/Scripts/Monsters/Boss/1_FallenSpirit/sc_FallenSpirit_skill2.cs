using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_FallenSpirit_skill2 : MonoBehaviour
{
    private SpriteRenderer thesprite;

    void Start()
    {
        thesprite = GetComponent<SpriteRenderer>();
        msc_Sound.instance.SoundPlay(13);
        StartCoroutine(SkillCoroutine());
    }

    private IEnumerator SkillCoroutine()
    {
        WaitForSeconds interval = new WaitForSeconds(0.01f);
        Color thecolor = thesprite.color;
        while (thecolor.a > 0)
        {
            thecolor.a -= 0.01f;
            thesprite.color = thecolor;
            yield return interval;
        }
        Destroy(gameObject);
    }
}
