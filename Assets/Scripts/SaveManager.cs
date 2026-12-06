using UnityEngine;
using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance{get; private set;}

    // What I will save:
    public int level;
    public int misticNumber;
    public int deaths;
    public int currentDeaths;
    public int equippedModel;
    public int purchased;
    // Array di morti per livello;
    
    private void Awake(){
        if (instance != null && instance != this){
            Destroy(gameObject);
        }else {instance = this;}

        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Load(){
        if (File.Exists(Application.persistentDataPath+"/progress.mstc")){
            BinaryFormatter bf = new BinaryFormatter();
            FileStream file = File.Open(Application.persistentDataPath+"/progress.mstc", FileMode.Open);
            PlayerData_Storage data = (PlayerData_Storage)bf.Deserialize(file);

            level = data.level;
            misticNumber = data.misticNumber;
            deaths = data.deaths;
            currentDeaths = data.currentDeaths;
            purchased = data.purchased;
            equippedModel = data.equippedModel;
        }
    }

    public void Save(){
        BinaryFormatter bf = new BinaryFormatter();
        FileStream file = File.Create(Application.persistentDataPath+"/progress.mstc");
        PlayerData_Storage data = new PlayerData_Storage();

        data.level = level;
        data.misticNumber = misticNumber; 
        data.deaths = deaths;
        data.currentDeaths = currentDeaths;
        data.purchased = purchased;
        data.equippedModel = equippedModel;

        bf.Serialize(file,data);
        file.Close();
    }
}
[Serializable]
class PlayerData_Storage{
    public int level;
    public int misticNumber;
    public int deaths;
    public int currentDeaths;
    public int equippedModel;   // il modello selezionato
    public int purchased;       // il numero dei modelli presi
}