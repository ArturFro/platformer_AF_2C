using System.Collections;
using System.Collections.Generic;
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

    [SerializeField] private float normalSpeed;
    [SerializeField] private float superSpeed;
    [SerializeField] private SpriteRenderer rend;
    [SerializeField] private Sprite[] cat;
    [SerializeField] private int catId;
    [SerializeField] private float timer, step;
    




    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");   
        wektorek.Set(horizontalInput * speed, rig.velocity.y);
        rig.velocity = wektorek;

        if(Input.GetAxis("Horizontal") != 0)
        {
            
            timer += Time.deltaTime;
            if(timer > step)
            {
                catId ++;
                if(catId > cat.Length -1)
                {
                    catId = 0;
                }
                timer = 0;
            }
            rend.sprite = cat[catId];
        }
        else
        {
            rend.sprite = cat[0];
            catId = 0;
        }

        if(Input.GetKeyDown(KeyCode.Space)&& groundCheck.onGround == true)
        {
            rig.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            groundCheck.onGround = false;
        }

        if(Input.GetKeyDown("a") || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            rend.flipX = true;
        }

        if(Input.GetKeyDown("d") || Input.GetKeyDown(KeyCode.RightArrow))
        {
            rend.flipX = false;
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.CompareTag("u stand here"))
        {
            transform.SetParent(collision.transform.parent);
            speed = superSpeed;
        }  
    }
    void OnTriggerExit2D(Collider2D collision)
    {
        if(collision.CompareTag("u stand here"))
        {
            transform.SetParent(null);
            speed = normalSpeed;
        }  
    }
}
