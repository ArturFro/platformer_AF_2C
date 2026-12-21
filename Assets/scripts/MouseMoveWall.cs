using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMoveWall : MonoBehaviour
{
    public Transform positive;
    public Transform negative;
    public Vector2 direction;
    public float power1, power2, power3;
    public float velocity;
    
    [SerializeField] private Vector3 previousPosition;

    

    void Start()
    {
        previousPosition = transform.position;
    }
    void Update()
    {
        float distance = Vector3.Distance(transform.position, previousPosition);

        
        velocity = distance / Time.deltaTime;

        
        previousPosition = transform.position;    
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //print("aaaaa");
        if(other.CompareTag("Player") || other.CompareTag("Prop"))
        {   
            print(velocity);
            if(velocity > 0.1f && velocity < 10)
            {
                other.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                other.GetComponent<Rigidbody2D>().AddForce(direction * power1);
            }

            if(velocity >= 10 && velocity < 20)
            {
                other.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                other.GetComponent<Rigidbody2D>().AddForce(direction * power2);
            }

            if(velocity > 20)
            {
                other.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                other.GetComponent<Rigidbody2D>().AddForce(direction * power3);
            }
            
            
        } 
        
        //print("heheszki");



    }
    
}
