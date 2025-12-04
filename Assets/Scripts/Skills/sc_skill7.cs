using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_skill7 : MonoBehaviour
{
    /*스킬7(메테오)*/

    private Animator skillanim;

    void Start()
    {
        skillanim = GetComponent<Animator>();
        StartCoroutine(Skill7Coroutine());
    }

    private IEnumerator Skill7Coroutine()
    {
        while (skillanim.GetCurrentAnimatorStateInfo(0).normalizedTime < 1f)
        {
            yield return null;
        }
        Destroy(gameObject);
    }
}
