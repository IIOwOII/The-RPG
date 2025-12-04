using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class sc_skill5 : MonoBehaviour
{
    /*스킬5(저격)*/
    private Rigidbody2D therigid;
    private GameObject target;
    private Vector3 targetvector;

    void Start()
    {
        therigid = GetComponent<Rigidbody2D>();
        target = FindNearestObjectByTag("Enemy");
        if (target == null)
            Destroy(gameObject);
        else
            targetvector = target.transform.position;
    }

    void FixedUpdate()
    {
        therigid.linearVelocity = (targetvector - transform.position).normalized * 50;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Destroy(gameObject);
        }
    }

    private GameObject FindNearestObjectByTag(string tag)
    {
        // 탐색할 오브젝트 목록을 List 로 저장합니다.
        var objects = GameObject.FindGameObjectsWithTag(tag).ToList();

        // LINQ 메소드를 이용해 가장 가까운 적을 찾습니다.
        var neareastObject = objects.OrderBy(obj => { return Vector3.Distance(transform.position, obj.transform.position); }).FirstOrDefault();

        return neareastObject;
    }
}
