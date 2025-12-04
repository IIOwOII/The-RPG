using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_SlashedEffect : MonoBehaviour
{
    private msc_Battle thebattle;

    void Awake()
    {
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        thebattle.slashedeffectnumber++;
        if (thebattle.slashedeffectnumber <= 3)
            GetComponent<AudioSource>().Play();
        Invoke("EffectEnd", 0.2f);
    }

    private void EffectEnd()
    {
        thebattle.slashedeffectnumber--;
        Destroy(gameObject);
    }
}
