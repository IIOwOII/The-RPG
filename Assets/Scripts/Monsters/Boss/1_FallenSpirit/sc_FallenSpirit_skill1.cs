using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_FallenSpirit_skill1 : MonoBehaviour
{
    private msc_Player theplayer;

    private SpriteRenderer thesprite;
    private Rigidbody2D therigid;
    private Color thecolor;
    private WaitForSeconds interval;
    private Vector2 movevector;
    private Transform node;
    private bool ismove = false;

    void Awake()
    {
        theplayer = msc_Player.instance;
        node = GameObject.FindGameObjectWithTag("Enemy").transform;
    }

    void Start()
    {
        thesprite = GetComponent<SpriteRenderer>();
        therigid = GetComponent<Rigidbody2D>();
        StartCoroutine(SkillCoroutine());
        thecolor = thesprite.color;
        interval = new WaitForSeconds(0.02f);
    }

    void FixedUpdate()
    {
        if (ismove)
            therigid.AddForce(movevector);
        else
            transform.RotateAround(node.position, Vector3.forward, 50 * Time.deltaTime);
    }

    private IEnumerator SkillCoroutine()
    {
        yield return new WaitForSeconds(1f);
        movevector = new Vector2(theplayer.transform.position.x - transform.position.x,
            theplayer.transform.position.y - transform.position.y).normalized;
        ismove = true;
        while (thecolor.a > 0)
        {
            thecolor.a -= 0.01f;
            thesprite.color = thecolor;
            yield return interval;
        }
        Destroy(gameObject);
    }
}
