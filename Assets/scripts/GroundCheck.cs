using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public bool onGround;

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("Ground") || collision.CompareTag("Horizontal") || collision.CompareTag("Vertical") || collision.CompareTag("u stand here") || collision.CompareTag("Prop"))
        {
            onGround = true;
        }  
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("Ground") || collision.CompareTag("Horizontal") || collision.CompareTag("Vertical") || collision.CompareTag("u stand here") || collision.CompareTag("Prop"))
        {
            onGround = false;
        }    
    }

}
