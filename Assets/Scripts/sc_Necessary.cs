using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_Necessary : MonoBehaviour
{
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);
    }
}
