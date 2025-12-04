using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_SlashEffect : MonoBehaviour
{
    private msc_Battle thebattle;

    void Awake()
    {
        thebattle = FindObjectOfType<msc_Battle>();
    }

    void Start()
    {
        thebattle.slasheffectnumber++;
        if (thebattle.slasheffectnumber <= 5)
            GetComponent<AudioSource>().Play();
        Invoke("EffectEnd", 0.2f);
    }

    private void EffectEnd()
    {
        thebattle.slasheffectnumber--;
        Destroy(gameObject);
    }
}
