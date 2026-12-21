using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    public Rigidbody2D rig;
    public Vector2 wektorek;
    void Update()
    {
        rig.MovePosition(wektorek);

           
    }
}
