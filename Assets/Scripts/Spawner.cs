using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public bool infinite = false;
    public Transform player;
    public int zInizioOstacoli = 180;
    public List<GameObject> listaPreset;
    GameObject ostacolo;
    public float zOstacoli;
    
    // Start is called before the first frame update
    void Start()
    {
        listaPreset = new List<GameObject>(Resources.LoadAll<GameObject>("PresetLivelli"));
        player = GameObject.Find("playerModel_Centered").transform;

        int indice = Random.Range(0,listaPreset.Count);
        // Instantiate(cosa, dove, rotazione)
        ostacolo = Instantiate(listaPreset[indice], new Vector3(0,1,zInizioOstacoli), Quaternion.identity);
        zOstacoli = zInizioOstacoli;
    }

    // Update is called once per frame
    void Update()
    {
        if (infinite){
            if (zOstacoli - player.position.z < 180){
                int indice = Random.Range(0,listaPreset.Count);
                // Instantiate(cosa, dove, rotazione)
                ostacolo = Instantiate(listaPreset[indice], new Vector3(0,1,(zOstacoli + 170)), Quaternion.identity);
                zOstacoli = ostacolo.transform.position.z;
            }
            
        }
        // Instatiate when the half is surpassed
        /*int indice = Random.Range(0,2);
        Instantiate(listaPreset[indice], new Vector3(0,1,450), Quaternion.identity);
        Debug.Log(listaPreset[indice].transform.position.z);
        */
    }
}
