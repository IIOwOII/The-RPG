using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class msc_Attack : MonoBehaviour
{
    /*플레이어 공격(스킬)에 적용되는 스크립트*/

    public int dmg; //공격의 최종 데미지
    public float dmgmultiplier; //데미지 계수

    void Awake()
    {
        dmg = (int)(msc_Player.instance.weaponatk * dmgmultiplier);
    }
}
