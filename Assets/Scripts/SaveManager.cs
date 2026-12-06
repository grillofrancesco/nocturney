using UnityEngine;
using System;
#if !UNITY_WEBGL
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
#endif

public class SaveManager : MonoBehaviour
{
    public static SaveManager instance{get; private set;}

    // Chiave PlayerPrefs (nel browser finisce in IndexedDB)
    const string SaveKey = "progress";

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
            return;
        }
        instance = this;

        DontDestroyOnLoad(gameObject);
        Load();
    }

    public void Load(){
        PlayerData_Storage data = null;

        if (PlayerPrefs.HasKey(SaveKey)){
            data = JsonUtility.FromJson<PlayerData_Storage>(PlayerPrefs.GetString(SaveKey));
        }
#if !UNITY_WEBGL
        else {
            data = LoadLegacyFile();
        }
#endif
        if (data == null) return;

        level = data.level;
        misticNumber = data.misticNumber;
        deaths = data.deaths;
        currentDeaths = data.currentDeaths;
        purchased = data.purchased;
        equippedModel = data.equippedModel;
    }

    public void Save(){
        PlayerData_Storage data = new PlayerData_Storage();

        data.level = level;
        data.misticNumber = misticNumber;
        data.deaths = deaths;
        data.currentDeaths = currentDeaths;
        data.purchased = purchased;
        data.equippedModel = equippedModel;

        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(data));
        PlayerPrefs.Save();     // Nel browser scrive subito su IndexedDB
    }

#if !UNITY_WEBGL
    // Vecchi salvataggi desktop (progress.mstc): letti una volta, poi si usa PlayerPrefs
    PlayerData_Storage LoadLegacyFile(){
        string path = Application.persistentDataPath + "/progress.mstc";
        if (!File.Exists(path)) return null;
        try {
            using (FileStream file = File.Open(path, FileMode.Open)){
#pragma warning disable SYSLIB0011, CS0618
                return (PlayerData_Storage)new BinaryFormatter().Deserialize(file);
#pragma warning restore SYSLIB0011, CS0618
            }
        } catch (Exception e){
            Debug.LogWarning("Impossibile leggere il vecchio salvataggio: " + e.Message);
            return null;
        }
    }
#endif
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
