using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//오브젝트 데이터 모음
public class msc_ObjectData : MonoBehaviour
{
    //정적할당
    public static msc_ObjectData instance;

    //조사 중 여부
    private bool isinteracting;

    //StockBlock 타일 저장
    public GameObject stockblocktile;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        isinteracting = false;
    }

    public void Interaction(int _objnum)
    {
        if (!isinteracting)
        {
            isinteracting = true;
            switch (_objnum)
            {
                case 1: //save
                    SaveAction();
                    break;
                default:
                    break;
            }
        }
    }

    //데이터 저장(1번 object)
    private void SaveAction()
    {
        msc_SaveLoad thesave;
        thesave = FindObjectOfType<msc_SaveLoad>();
        thesave.DataSave();
        msc_Dialog.instance.Notice("데이터를 저장했습니다.");
        StartCoroutine(EndInteraction(3f));
    }

    //StockBlock 타일맵 관리
    public void StockBlockTileOff()
    {
        stockblocktile.SetActive(false);
        stockblocktile = null;
    }

    //대기 후 조사 종료
    private IEnumerator EndInteraction(float _waitingsec)
    {
        yield return new WaitForSeconds(_waitingsec);
        isinteracting = false;
    }
}
