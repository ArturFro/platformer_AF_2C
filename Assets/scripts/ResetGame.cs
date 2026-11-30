using UnityEngine.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResetGame : MonoBehaviour
{
    [SerializeField] private KeyCode reset;
    [SerializeField] private float timeToHoldDown;
    [SerializeField] private float holdingDown;
    [SerializeField] private Image bar;
    [SerializeField] [Range(0f, 1f)] private float x;
    [SerializeField] private GameObject outline;

    void Start()
    {
        outline.SetActive(false);
        bar.fillAmount = 0;
    }
    void Update()
    {
        if(Input.GetKeyDown(reset))
        {
            outline.SetActive(true);
        }
        
        if(Input.GetKeyUp(reset))
        {
            outline.SetActive(false);
        }
        if(Input.GetKey(reset))
        {
            holdingDown += Time.deltaTime;
            bar.fillAmount = holdingDown / timeToHoldDown;
            if(holdingDown >= timeToHoldDown)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                holdingDown = 0;
            }
            
        }
        else
        {
            holdingDown = 0;
            bar.fillAmount = 0;
        }  

        
        
    }
}
