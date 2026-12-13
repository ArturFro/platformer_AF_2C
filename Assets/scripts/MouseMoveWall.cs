using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseMoveWall : MonoBehaviour
{
    public Transform positive;
    public Transform negative;
    public Vector2 direction;
    public float power;
    public float velocity;
    
    [SerializeField] private Vector3 previousPosition;

    

    void Start()
    {
        previousPosition = transform.position;
    }
    void FixedUpdate()
    {
        float distance = Vector3.Distance(transform.position, previousPosition);

        
        velocity = distance / Time.deltaTime;

        
        previousPosition = transform.position;    
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //print("aaaaa");
        if(other.CompareTag("Player"))
        {   
            print(velocity);
            if(velocity > 25)
            {
                velocity = 25;
            }
            other.GetComponent<Rigidbody2D>().AddForce(direction * velocity * power);
            
        } 
        
        //print("heheszki");



    }
    
}
