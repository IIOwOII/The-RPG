using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_skill4 : MonoBehaviour
{
    /*스킬4(회복)*/

    private SpriteRenderer thesprite;
    private Color thecolor;

    void Start()
    {
        thesprite = GetComponent<SpriteRenderer>();
        StartCoroutine(Skill4Coroutine());
    }

    void Update()
    {
        transform.position = msc_Player.instance.transform.position;
    }

    private IEnumerator Skill4Coroutine()
    {
        thecolor = thesprite.color;
        WaitForSeconds interval = new WaitForSeconds(0.01f);
        while (thecolor.a > 0)
        {
            thecolor.a -= 0.01f;
            thesprite.color = thecolor;
            yield return interval;
        }
        Destroy(gameObject);
    }
}
