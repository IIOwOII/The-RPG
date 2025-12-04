using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_Spawner : MonoBehaviour
{
    /*몬스터 스포너*/

    private Transform theplayerlocation; //플레이어 위치
    private float thedistance; //플레이어와 스포너 사이의 거리 제곱
    public int areanumber; //지역 위치(적 종류)
    public int spawnenemynumber; //스폰할 적 번호
    private GameObject spawnenemy;
    public float FirstInterval; //처음 스폰까지의 시간
    public float RepeatInterval; //그 후 스폰까지의 시간(반복)

    void Awake()
    {
        //적 할당
        switch (areanumber)
        {
            case 0: //필드
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_field[spawnenemynumber];
                break;
            case 1: //정령의 숲
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_spirit[spawnenemynumber];
                break;
            case 2: //고대의 성
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_castle[spawnenemynumber];
                break;
            case 3: //침묵의 설산
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_snow[spawnenemynumber];
                break;
            case 4: //미지의 공장
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_factory[spawnenemynumber];
                break;
            case 5: //신성의 영역
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_divine[spawnenemynumber];
                break;
            case 6: //시간의 방
                spawnenemy = FindObjectOfType<msc_Battle>().enemies_time[spawnenemynumber];
                break;
        }

        //플레이어 할당
        theplayerlocation = msc_Player.instance.transform;
    }

    void Start()
    {
        //적 스폰 반복
        InvokeRepeating("SpawnEnemy", FirstInterval, RepeatInterval);
    }

    private void SpawnEnemy()
    {
        thedistance = Vector3.SqrMagnitude(this.transform.position - theplayerlocation.position);
        if (4 < thedistance && thedistance < 256) //거리가 2 초과, 16 미만일때 스폰
            Instantiate(spawnenemy, this.transform);
    }
}
