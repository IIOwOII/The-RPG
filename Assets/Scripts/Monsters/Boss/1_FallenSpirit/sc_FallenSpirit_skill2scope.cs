using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_FallenSpirit_skill2scope : MonoBehaviour
{
    public GameObject skill;

    void Start()
    {
        transform.position = msc_Player.instance.transform.position;
        Invoke("SkillOn", 0.8f);
    }

    private void SkillOn()
    {
        Instantiate(skill, transform.position, transform.rotation);
        Destroy(gameObject);
    }
}
