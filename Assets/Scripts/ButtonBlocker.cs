using UnityEngine.UI;
using UnityEngine;

public class ButtonBlocker : MonoBehaviour
{
    [Header("Array Pulsanti Livelli")]
    int livelliSbloccati;
    public Button[] lvlButtons;
    [Header("Livelli impossibili")]
    public Button[] impButtons;

    void Awake(){
        livelliSbloccati = SaveManager.instance.level;
        // Sblocca tutti
        for (int i=0; i<lvlButtons.Length; i++){
            if (i > livelliSbloccati){
                lvlButtons[i].interactable = false;
            }
        }
        // Sblocca impossibili
        bool mode;
        if (livelliSbloccati >= 15){
            mode = true;
        }else{
            mode = false;
        }
        for (int i=0; i< impButtons.Length; i++){
            impButtons[i].interactable = mode;
        }
    }
}