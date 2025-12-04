using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_skill1 : MonoBehaviour
{
    /*스킬1(장풍)*/

    private float speed; //공격의 발사 속도
    private Color thecolor;
    SpriteRenderer thesprite;

    void Start()
    {
        thesprite = GetComponent<SpriteRenderer>();
        thecolor = thesprite.color;
        speed = Random.Range(2f, 4f);
        Vector2 movingvec = new Vector2(msc_Player.instance.movevector.x, msc_Player.instance.movevector.y).normalized * speed;
        GetComponent<Rigidbody2D>().AddForce(Quaternion.Euler(0, 0, Random.Range(-30f, 30f)) * movingvec);
        StartCoroutine(SkillAct());
    }

    private void DestroyAttack()
    {
        Destroy(gameObject);
    }

    private IEnumerator SkillAct()
    {
        WaitForSeconds interval = new WaitForSeconds(0.01f);
        while (thecolor.a > 0)
        {
            thecolor.a -= 0.01f;
            thesprite.color = thecolor;
            yield return interval;
        }
        DestroyAttack();
    }
}
