using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Uwon : MonoBehaviour
{
    [SerializeField] private GameObject screen;


    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Prop"))
        {
           screen.SetActive(true); 
        }
        
    }
}
