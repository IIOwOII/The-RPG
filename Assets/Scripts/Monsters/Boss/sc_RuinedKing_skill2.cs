using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_RuinedKing_skill2 : MonoBehaviour
{
    private BoxCollider2D thebox;
    public ParticleSystem theparticle;

    void Awake()
    {
        thebox = GetComponent<BoxCollider2D>();
    }

    void Start()
    {
        Invoke("Destroythis", 3f);
    }

    public void ColliderOn()
    {
        thebox.enabled = true;
    }

    public void ColliderOff()
    {
        GetComponent<msc_obstacle>().enabled = false;
        thebox.enabled = false;
    }

    public void ParticleOn()
    {
        msc_Sound.instance.SoundPlay(20);
        theparticle.Play();
    }

    public void Destroythis()
    {
        Destroy(gameObject);
    }
}
