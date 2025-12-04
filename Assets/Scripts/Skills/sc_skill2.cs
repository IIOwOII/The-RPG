using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_skill2 : MonoBehaviour
{
    public Animator skillanim;

    void Start()
    {
        StartCoroutine(SkillEnd());
    }

    void Update()
    {
        transform.position = msc_Player.instance.transform.position;
    }

    private IEnumerator SkillEnd()
    {
        while (skillanim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
        Destroy(gameObject);
    }
}
