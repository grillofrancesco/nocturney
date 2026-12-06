using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndGameCredits : MonoBehaviour
{
    public GameObject startGameUI;
    public GameObject endGameUI;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    public void Show(){
        Debug.Log("Showing Credits");
        startGameUI.SetActive(false);
        endGameUI.SetActive(true);
    }
    public void Hide(){
        Debug.Log("Hiding Credits");
        endGameUI.SetActive(false);
        startGameUI.SetActive(true);
    }
}
