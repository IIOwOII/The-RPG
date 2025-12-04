using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class sc_yellowball : MonoBehaviour
{
    public Transform node;

    void FixedUpdate()
    {
        transform.RotateAround(node.position, Vector3.forward, 50 * Time.deltaTime);
    }
}
