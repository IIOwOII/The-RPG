using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class msc_Sound : MonoBehaviour
{
    //정적할당
    public static msc_Sound instance;

    //음원
    public AudioClip[] clips;

    //음원 볼륨
    public float SEvolume;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SEvolume = 1;
    }

    void Update()
    {
        if (SEvolume > 1)
            SEvolume = 1;
        else if (SEvolume < 0)
            SEvolume = 0;
    }

    public void SoundPlay(int _track)
    {
        GameObject soundobject = new GameObject("sound" + _track); //매개 오브젝트 생성
        soundobject.transform.SetParent(this.transform); //부모 할당
        AudioSource soundobjectsource = soundobject.AddComponent<AudioSource>(); //오디오 소스 할당
        soundobjectsource.clip = clips[_track];
        soundobjectsource.loop = false;
        soundobjectsource.volume = SEvolume;
        soundobjectsource.Play();
        Destroy(soundobject, clips[_track].length); //효과음 종료 후 파괴
    }
}
