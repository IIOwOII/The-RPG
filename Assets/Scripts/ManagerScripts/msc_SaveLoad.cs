using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Linq;
using UnityEngine.SceneManagement;

public class msc_SaveLoad : MonoBehaviour
{
    [System.Serializable]
    //세이브할 데이터
    public class Data
    {
        //플레이어 스텟
        public int player_level;
        public float player_maxhp;
        public float player_maxmp;
        public int player_exp;
        public float player_maxexp;

        //무기
        public int weaponnumber;

        //방 번호
        public int roomnumber;

        //워프존 포탈 활성화
        public bool[] switch_warpzone;

        //진행된 이벤트
        public bool[] switch_event;
    }

    public Data data;
    msc_Player theplayer;
    msc_Progress theprogress;

    //세이브
    public void DataSave()
    {
        //데이터 제공할 스크립트 불러오기
        theplayer = FindObjectOfType<msc_Player>();
        theprogress = FindObjectOfType<msc_Progress>();

        #region 저장 데이터
        data.player_level = theplayer.level;
        data.player_maxhp = theplayer.maxhp;
        data.player_maxmp = theplayer.maxmp;
        data.player_exp = theplayer.exp;
        data.player_maxexp = theplayer.maxexp;

        data.weaponnumber = theplayer.weaponnumber;

        data.roomnumber = theplayer.roomnumber;

        data.switch_warpzone = theprogress.switch_warpzone;

        data.switch_event = theprogress.switch_event;
        #endregion

        //세이브 과정
        BinaryFormatter bf = new BinaryFormatter(); //변환기
        FileStream file = File.Create(Application.dataPath + "/Save"); //세이브 파일
        bf.Serialize(file, data); //변환
        file.Close();
    }

    //로드
    public void DataLoad()
    {
        //데이터 제공받을 스크립트 불러오기
        theplayer = FindObjectOfType<msc_Player>();
        theprogress = FindObjectOfType<msc_Progress>();

        BinaryFormatter bf = new BinaryFormatter();
        FileInfo fileinfo = new FileInfo(Application.dataPath + "/Save"); //세이브 파일

        if (fileinfo.Exists) //세이브 파일이 있을 경우
        {
            FileStream file = File.Open(Application.dataPath + "/Save", FileMode.Open);
            data = (Data)bf.Deserialize(file); //변환

            #region 로드 데이터
            theplayer.level = data.player_level;
            theplayer.maxhp = data.player_maxhp;
            theplayer.hp = (int)theplayer.maxhp;
            theplayer.maxmp = data.player_maxmp;
            theplayer.mp = (int)theplayer.maxmp;
            theplayer.exp = data.player_exp;
            theplayer.maxexp = data.player_maxexp;

            theplayer.WeaponChange(data.weaponnumber);

            theplayer.roomnumber = data.roomnumber;

            theprogress.switch_warpzone = data.switch_warpzone;

            theprogress.switch_event = data.switch_event;
            #endregion

            file.Close();

            //로딩
            StartCoroutine(LoadingCoroutine());
        }
        else //세이브 파일이 없을 경우
        {
            sc_Loading theloading;
            theloading = FindObjectOfType<sc_Loading>();
            theloading.FirstSetting();
        }
    }

    //로딩
    private IEnumerator LoadingCoroutine()
    {
        yield return new WaitForSeconds(1f);

        msc_Screen.instance.LoadingEffect(false);

        //스크린 페이드 인
        msc_Screen.instance.FadeIn(0.01f);

        //씬 이동
        SceneManager.LoadScene(data.roomnumber);
        msc_Screen.instance.ismoveeffect = true; //맵 전환 효과 On
    }
}
