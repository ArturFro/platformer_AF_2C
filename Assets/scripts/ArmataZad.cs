using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ArmataZad : MonoBehaviour
{
    public GameObject bullet;
    public Transform shootPoint;
    public float bulletForce;
    public float rotationSpeed = 10;
    public float maxForce;
    public float loadSpeed;
    public SpriteRenderer feedback;
    public Gradient gradient;
    
    void Start()
    {
        
    }

    
    void Update()
    {
         
        transform.Rotate(0, 0, -rotationSpeed * Time.deltaTime *  Input.GetAxis("Horizontal"));
      
        if(Input.GetKey(KeyCode.F) && bulletForce <= maxForce)
        {
            bulletForce += loadSpeed * Time.deltaTime;
            
        }
        if(Input.GetKeyUp(KeyCode.F))
        {
            GameObject spawned = Instantiate(bullet, shootPoint.position, shootPoint.rotation, null);
            Rigidbody2D spawnedRB = spawned.GetComponent<Rigidbody2D>();
            spawnedRB.AddForce(shootPoint.up * bulletForce, ForceMode2D.Impulse);
            print(bulletForce);
            bulletForce = 0;
            
        }

        feedback.color = gradient.Evaluate(bulletForce / maxForce);
    }
}
