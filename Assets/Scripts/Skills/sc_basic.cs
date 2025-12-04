using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_basic : MonoBehaviour
{
    /*일반 공격*/

    public float duration; //지속시간
    public float speed; //공격의 발사 속도

    void Start()
    {
        gameObject.transform.rotation = msc_Player.instance.weapon.transform.rotation; //무기 방향과 동일
        GetComponent<Rigidbody2D>().AddForce(new Vector2(msc_Player.instance.movevector.x, msc_Player.instance.movevector.y).normalized * speed);
        Invoke("DestroyAttack", duration);
    }

    private void DestroyAttack()
    {
        Destroy(gameObject);
    }
}
