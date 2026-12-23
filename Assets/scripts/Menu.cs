using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    [SerializeField] private string sceneName;
    [SerializeField] private GameObject credits;
    [SerializeField] private GameObject menu;
    public void Play()
    {
        SceneManager.LoadScene(sceneName);   
    }
    public void Quit()
    {
        Application.Quit();  
    }
    
    public void Credits()
    {
        menu.SetActive(false);
        credits.SetActive(true);  
    }
    public void GoBack()
    {
        credits.SetActive(false);
        menu.SetActive(true);  
    }
}
