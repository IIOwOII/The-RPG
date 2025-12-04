using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class sc_skill3 : MonoBehaviour
{
    /*스킬3(유도탄)*/

    public int skill3number;
    private SpriteRenderer thesprite;
    private Rigidbody2D therigid;
    private Color color;
    private WaitForSeconds interval;
    private GameObject nearenemy;
    private Vector2 movevector;
    private Vector3 firstpos;
    private bool ismove = false;

    void Start()
    {
        thesprite = GetComponent<SpriteRenderer>();
        therigid = GetComponent<Rigidbody2D>();
        StartCoroutine(Skill3Coroutine());
        color = thesprite.color;
        interval = new WaitForSeconds(0.01f);
        switch (skill3number)
        {
            case 0:
                firstpos = new Vector3(transform.position.x, transform.position.y + 1.5f, transform.position.z);
                break;
            case 1:
                firstpos = new Vector3(transform.position.x - 1.3f, transform.position.y - 0.75f, transform.position.z);
                break;
            case 2:
                firstpos = new Vector3(transform.position.x + 1.3f, transform.position.y - 0.75f, transform.position.z);
                break;
        }
    }

    void FixedUpdate()
    {
        if (ismove)
            therigid.AddForce(movevector);
        else
            transform.position = Vector3.Lerp(transform.position, firstpos, 5 * Time.deltaTime);
    }

    private IEnumerator Skill3Coroutine()
    {
        yield return new WaitForSeconds(1f);
        nearenemy = FindNearestObjectByTag("Enemy");
        if (nearenemy != null)
        {
            movevector = new Vector2(nearenemy.transform.position.x - transform.position.x,
                nearenemy.transform.position.y - transform.position.y).normalized;
            ismove = true;
        }
        while (color.a > 0)
        {
            color.a -= 0.01f;
            thesprite.color = color;
            yield return interval;
        }
        Destroy(gameObject);
    }

    private GameObject FindNearestObjectByTag(string tag)
    {
        // 탐색할 오브젝트 목록을 List 로 저장합니다.
        var objects = GameObject.FindGameObjectsWithTag(tag).ToList();

        // LINQ 메소드를 이용해 가장 가까운 적을 찾습니다.
        var neareastObject = objects.OrderBy(obj => {return Vector3.Distance(transform.position, obj.transform.position);}).FirstOrDefault();

        return neareastObject;
    }
}
