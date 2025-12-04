using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class msc_Camera : MonoBehaviour
{
    private msc_Player theplayer;

    //카메라 자기 자신
    private Camera thecamera;

    //카메라가 따라다닐 대상 변수
    public Transform target;
    public Vector3 targetposition;

    //카메라 시네마틱 움직임
    private bool issinematic;
    private Vector3 objectiveposition;

    //카메라가 움직일 영역 관련 변수
    public BoxCollider2D bound;
    private Vector3 minbound;
    private Vector3 maxbound;
    private Vector3 cenbound;
    private Vector3 boundextent;
    private float halfwidth;
    private float halfheight;
    private float clampedX;
    private float clampedY;

    void Awake()
    {
        thecamera = GetComponent<Camera>();
    }

    void Start()
    {
        halfheight = thecamera.orthographicSize;
        halfwidth = halfheight * Screen.width / Screen.height;
        issinematic = false;
        //플레이어 로딩 후 플레이어 호출(따라서 Start에 함수 기입)
        theplayer = msc_Player.instance;
    }

    void LateUpdate()
    {
        if (null != target)
        {
            //카메라 이동
            targetposition.Set(target.transform.position.x, target.transform.position.y, this.transform.position.z);
            this.transform.position = targetposition;

            if (null != bound)
            {
                //카메라 영역
                if (halfwidth < boundextent.x)
                    clampedX = Mathf.Clamp(this.transform.position.x, minbound.x + halfwidth, maxbound.x - halfwidth);
                else //카메라 너비가 맵 너비보다 넓을 때
                    clampedX = cenbound.x;

                if (halfheight < boundextent.y)
                    clampedY = Mathf.Clamp(this.transform.position.y, minbound.y + halfheight, maxbound.y - halfheight);
                else //카메라 높이가 맵 높이보다 높을 때
                    clampedY = cenbound.y;

                //카메라 최종이동
                this.transform.position = new Vector3(clampedX, clampedY, -10f);
            }
        }

        //시네마틱 움직임
        if (issinematic)
        {
            this.transform.position = Vector3.Lerp(this.transform.position, objectiveposition, 3 * Time.deltaTime);
        }
    }

    public void SetBound(BoxCollider2D newbound)
    {
        bound = newbound;
        minbound = bound.bounds.min;
        maxbound = bound.bounds.max;
        cenbound = bound.bounds.center;
        boundextent = bound.bounds.extents;
    }

    public void CameraSinematicMove(Vector3 _vector, float _sec, bool _isreset)
    {
        target = null; //타겟 해제
        theplayer.canmove = false; //플레이어 움직임 통제
        objectiveposition = new Vector3(_vector.x, _vector.y, transform.position.z);
        issinematic = true; //시네마틱 움직임 활성화
        StartCoroutine(CameraSinematicMoveCoroutine(_sec, _isreset));
    }

    private IEnumerator CameraSinematicMoveCoroutine(float _sec, bool _isreset)
    {
        yield return new WaitForSeconds(_sec);
        issinematic = false; //시네마틱 움직임 비활성화
        if (_isreset) //원상복귀
        {
            target = theplayer.transform; //타겟 지정
            theplayer.canmove = true; //플레이어 움직임 통제 해제
        }
    }
}
