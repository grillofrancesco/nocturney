using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
public class GameManager : MonoBehaviour
{

    bool gameFinito = false;
    [Header("UI Values")]
    public float restartDelay = 1f;
    public GameObject completeLevelUI;
    public Movimento move;
    public static int livelliSbloccati;
    [Header("Mistic Values")]
    public static int misticRaccolti; // Mistic portati a casa
    public static int misticInGame = 0; // Mistic raccolti nel livello
    public static int morti;
    public static int currentDeaths;
    [Header("Set Model")]
    public List<Mesh> listaModels;
    public List<Material> listaMaterials; 

    void Start(){
        // Gets data from file
        livelliSbloccati = SaveManager.instance.level;
        misticRaccolti = SaveManager.instance.misticNumber;
        morti = SaveManager.instance.deaths;
        currentDeaths = SaveManager.instance.currentDeaths;

        setPlayerModel();
    }

    public void CompleteLevel()
    {
        misticRaccolti = misticInGame;
        misticInGame = 0;
        move.enabled = false;
        Debug.Log(livelliSbloccati);
        // Calcolo livello superato:
        if ((SceneManager.GetActiveScene().buildIndex -1) > livelliSbloccati){
            livelliSbloccati += 1;
        }        
        Debug.Log("Mistic="+misticRaccolti+" Livello Sbloccato="+livelliSbloccati+" Morti="+morti);
        completeLevelUI.SetActive(true);
        // Save info
        SaveManager.instance.misticNumber = misticRaccolti;
        SaveManager.instance.level = livelliSbloccati;
        SaveManager.instance.deaths = morti;
        SaveManager.instance.currentDeaths = 0;
        SaveManager.instance.Save();
    }

    public void EndGame ()
    {
        if (gameFinito == false)
        {
            misticInGame = 0;
            gameFinito = true;
            Invoke("Restart", restartDelay);
        }
    }

    void Restart ()
    {
        Debug.Log("Mistic: "+ misticRaccolti);
        Time.timeScale = 1f;
        Time.fixedDeltaTime = .01f;
        morti += 1;
        currentDeaths += 1;
        SaveManager.instance.deaths = morti;
        SaveManager.instance.currentDeaths = currentDeaths;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void setPlayerModel(){
        int equippedModel = SaveManager.instance.equippedModel;
        GameObject player = GameObject.Find("playerModel_Centered");

        // Prendere tutti i modelli dalla cartella Resources/player_models in un array
        listaModels = new List<Mesh>(Resources.LoadAll<Mesh>("player_models"));
        listaMaterials = new List<Material>(Resources.LoadAll<Material>("player_materials"));

        Mesh modelMesh = listaModels[equippedModel];

        // impostare il modello corretto al player

        // Cambia modello
        if (player != null)
            player.GetComponent<MeshFilter>().mesh = modelMesh;     


        // Cambia materiale
        if (player != null)
            player.GetComponent<MeshRenderer>().sharedMaterial = listaMaterials[equippedModel];

    }

}

