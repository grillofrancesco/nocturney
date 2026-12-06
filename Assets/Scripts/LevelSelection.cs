using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelSelection : MonoBehaviour
{
    Text testoTutorial;
    Text testoNormali;
    Text testoMistici;
    int livelliSbloccati;
    void Start(){
        livelliSbloccati = SaveManager.instance.level;
        if (SceneManager.GetActiveScene().name == "Menù"){
            segnaLivelli();
        }
    }

    public void QuitGame(){
        Debug.Log("Quit Game");
        Application.Quit();
    }
    public void TornaBack() {
        SceneManager.LoadScene("StartScene");
    }
    public void caricaLivello(string level){
        SaveManager.instance.currentDeaths = 0;
        SceneManager.LoadScene(level);
    }

    void segnaLivelli(){
        testoTutorial = GameObject.Find("tutorialText").GetComponent<Text>();
        testoNormali = GameObject.Find("normalText").GetComponent<Text>();
        testoMistici = GameObject.Find("misticText").GetComponent<Text>();

        segnaTutorial();
        segnaNormali();
        segnaMistici();
    }


    public void segnaTutorial(){
        if (livelliSbloccati <= 6){
            testoTutorial.text = livelliSbloccati.ToString();
        } else {
            testoTutorial.text = "6";
        }
    }
    public void segnaNormali(){
        if (livelliSbloccati > 6){
            int counter = livelliSbloccati - 6;
            if (counter <= 10){
                testoNormali.text = counter.ToString();
                return;
            }
            testoNormali.text = "10";
        }else{
            testoNormali.text = "0";
        }
    }
    public void segnaMistici(){
        if (livelliSbloccati > 16){
            int counter = livelliSbloccati - 16;
            if (counter <= 6){
                testoMistici.text = counter.ToString();
                return;
            }
            testoMistici.text = "6";
        }else{
            testoMistici.text = "0";
        }
    }
}
