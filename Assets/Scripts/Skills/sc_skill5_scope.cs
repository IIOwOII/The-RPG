using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class sc_skill5_scope : MonoBehaviour
{
    /*스킬5(저격scope)*/
    private WaitForSeconds interval;
    private GameObject target;

    void Start()
    {
        interval = new WaitForSeconds(0.05f);
        StartCoroutine(Skill5Coroutine());
    }

    private GameObject FindNearestObjectByTag(string tag)
    {
        // 탐색할 오브젝트 목록을 List 로 저장합니다.
        var objects = GameObject.FindGameObjectsWithTag(tag).ToList();

        // LINQ 메소드를 이용해 가장 가까운 적을 찾습니다.
        var neareastObject = objects.OrderBy(obj => { return Vector3.Distance(transform.position, obj.transform.position); }).FirstOrDefault();

        return neareastObject;
    }

    private IEnumerator Skill5Coroutine()
    {
        for (int i = 0; i < 13; i++)
        {
            target = FindNearestObjectByTag("Enemy");
            if (target != null)
                transform.position = target.transform.position;
            yield return interval;
        }
        if (target != null)
            msc_Player.instance.Skill5trigger();
        Destroy(gameObject);
    }
}
