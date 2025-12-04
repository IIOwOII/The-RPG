using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_StockBlock : MonoBehaviour
{
    /*특정 조건에 출현하는 벽(트리거에 붙임)*/

    public GameObject stockblocktile;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        stockblocktile.SetActive(true);
        msc_ObjectData.instance.stockblocktile = stockblocktile;
    }
}
