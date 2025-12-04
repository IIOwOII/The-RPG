using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_Boat : MonoBehaviour
{
    public Sprite[] boatsprite;

    private Rigidbody2D rigid;
    private bool accelmove;
    private bool lerpmove;
    private Vector2 movevector;
    private Vector3 objectivepos;

    void Awake()
    {
        rigid = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        accelmove = false;
        lerpmove = false;
    }

    void Update()
    {
        if (objectivepos == transform.position)
            lerpmove = false;
    }

    void FixedUpdate()
    {
        if (accelmove)
        {
            rigid.AddForce(movevector);
        }
        else if (lerpmove)
        {
            transform.position = Vector3.Lerp(transform.position, objectivepos, Time.deltaTime);
        }
    }

    //보트 스프라이트 변경
    public void BoatChange(int _spritenum)
    {
        GetComponent<SpriteRenderer>().sprite = boatsprite[_spritenum];
    }

    //아래 이동
    public void DownSail()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        movevector = Vector2.down;
        accelmove = true;
    }

    //위 이동
    public void UpSail()
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        movevector = Vector2.up;
        accelmove = true;
    }

    //아래 정지
    public void DownDock(Vector3 _pos)
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        objectivepos = _pos;
        lerpmove = true;
    }

    //위 정지
    public void UpDock(Vector3 _pos)
    {
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        objectivepos = _pos;
        lerpmove = true;
    }
}
