using System.Runtime.Serialization;
using Unity.Collections;
using UnityEngine;

public class SendRay : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private GameObject moveWall;
    [SerializeField] private Vector3 wektor;

    private Camera cam;

    private void Awake()
    {
        cam = Camera.main;

        if (cam == null)
        {
            Debug.LogError("Nie znaleziono kamery MainCamera!");
        }
    }

    private void LateUpdate()
    {
        if(moveWall != null)
        {
            MoveHorizontal();
            MoveVertical();
        }
        if (Input.GetMouseButtonUp(0))
        {
            moveWall = null;  
        }
    }

    private void Update()
    {
        
        
        if (Input.GetMouseButton(0))
        {
            CheckWall();
        }
       
    }

    private void CheckWall()
    {
        if (cam == null)
            return;

        Vector3 mousePosition = cam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 point = new Vector2(mousePosition.x, mousePosition.y);

        Collider2D hit = Physics2D.OverlapPoint(point, layerMask);

        if (hit == null)
        {
            //Debug.Log("Nic nie trafiono!");
            return;
        }

        //Debug.Log("Trafiono: " + hit.name);

        if (hit.CompareTag("Horizontal"))
        {
            moveWall = hit.gameObject;
            
            //MoveHorizontal();
        }
        else if(hit.CompareTag("Vertical"))
        {
            moveWall = hit.gameObject;
            //MoveVertical();
        }
    }

    private void MoveVertical()
    {
        if(moveWall != null)
        {
            if(moveWall.CompareTag("Vertical"))
            {
                wektor = cam.ScreenToWorldPoint(Input.mousePosition) + Vector3.forward * 20;
                wektor.Set(moveWall.transform.position.x, wektor.y, wektor.z);
                //moveWall.transform.position = wektor;
                //moveWall.GetComponent<Rigidbody2D>().MovePosition(wektor);
                moveWall.GetComponent<Rigidbody2D>().position = wektor;
                if(moveWall.transform.position.y > moveWall.GetComponent<MouseMoveWall>().positive.position.y)
                {
                    wektor.Set(moveWall.transform.position.x,moveWall.GetComponent<MouseMoveWall>().positive.position.y, moveWall.transform.position.z);
                    moveWall.transform.position = wektor;
                    moveWall.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                }
                if(moveWall.transform.position.y < moveWall.GetComponent<MouseMoveWall>().negative.position.y)
                {
                    wektor.Set(moveWall.transform.position.x,moveWall.GetComponent<MouseMoveWall>().negative.position.y, moveWall.transform.position.z);
                    moveWall.transform.position = wektor;
                    moveWall.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                }
            }
            
        }  
    }

    private void MoveHorizontal()
    {
        if(moveWall != null)
        {
            if(moveWall.CompareTag("Horizontal"))
            {
                wektor = cam.ScreenToWorldPoint(Input.mousePosition) + Vector3.forward * 20;
                wektor.Set(wektor.x, moveWall.transform.position.y, wektor.z);
                // moveWall.transform.position = wektor;
                //moveWall.GetComponent<Rigidbody2D>().MovePosition(wektor);
                moveWall.GetComponent<Rigidbody2D>().position = wektor;
                if(moveWall.transform.position.x > moveWall.GetComponent<MouseMoveWall>().positive.position.x)
                {
                    wektor.Set(moveWall.GetComponent<MouseMoveWall>().positive.position.x, moveWall.transform.position.y, moveWall.transform.position.z);
                    moveWall.transform.position = wektor;
                    moveWall.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                }
                if(moveWall.transform.position.x < moveWall.GetComponent<MouseMoveWall>().negative.position.x)
                {
                    wektor.Set(moveWall.GetComponent<MouseMoveWall>().negative.position.x, moveWall.transform.position.y, moveWall.transform.position.z);
                    moveWall.transform.position = wektor;
                    moveWall.GetComponent<Rigidbody2D>().velocity = Vector3.zero;
                }
            }
        }     
    }
}