using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_skill6 : MonoBehaviour
{
    /*스킬6(혈사포)*/

    void Start()
    {
        StartCoroutine(Skill6Coroutine());
    }

    void Update()
    {
        transform.position = msc_Player.instance.transform.position;
    }

    private IEnumerator Skill6Coroutine()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }
}
