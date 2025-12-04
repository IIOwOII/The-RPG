using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_RuinedKing_skill2scope : MonoBehaviour
{
    private AudioSource theaudio;
    public GameObject theskill;

    void Awake()
    {
        theaudio = GetComponent<AudioSource>();
    }

    void Start()
    {
        StartCoroutine(SkillCoroutine());
    }

    private IEnumerator SkillCoroutine()
    {
        yield return new WaitForSeconds(1);
        theaudio.Stop();
        Instantiate(theskill, transform.position, Quaternion.identity);
        yield return new WaitForSeconds(1.5f);
        Destroy(gameObject);
    }
}
