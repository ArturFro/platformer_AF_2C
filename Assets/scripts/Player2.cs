using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;


public class Player2 : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rig;
    [SerializeField] private float speed;
    [SerializeField] private float horizontalInput;
    [SerializeField] private Vector2 wektorek;
    [SerializeField] private GroundCheck groundCheck;
    
    
    [SerializeField] private float jumpForce;
    [SerializeField] private float maxVerticalSpeed;


    




    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        // Vector2 vectorek = Vector2.right * horizontalInput;
        // rig.AddForce(vectorek);     
        wektorek.Set(horizontalInput * speed, rig.velocity.y);
        rig.velocity = wektorek;

        if(Input.GetKeyDown(KeyCode.Space)&& groundCheck.onGround == true)
        {
            rig.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            groundCheck.onGround = false;
        }
    }

    // void OnTriggerStay2D(Collider2D collision)
    // {
    //     if(collision.CompareTag("u stand here"))
    //     {
    //         transform.SetParent(collision.transform.parent);
    //     }  
    // }
    // void OnTriggerExit2D(Collider2D collision)
    // {
    //     if(collision.CompareTag("u stand here"))
    //     {
    //         transform.SetParent(null);
    //     }  
    // }
}
