using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Adattamenti per la build Web (Combo):
// - Application.Quit() nel browser non fa nulla, quindi i pulsanti "Esci" vengono nascosti.
public static class WebPlatform
{
#if UNITY_WEBGL && !UNITY_EDITOR
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init(){
        HideQuitButtons();
        SceneManager.sceneLoaded += (scene, mode) => HideQuitButtons();
    }
#endif

    static void HideQuitButtons(){
#if UNITY_2023_1_OR_NEWER
        Button[] buttons = Object.FindObjectsByType<Button>(FindObjectsInactive.Include, FindObjectsSortMode.None);
#else
        Button[] buttons = Object.FindObjectsOfType<Button>(true);
#endif
        foreach (Button button in buttons){
            var onClick = button.onClick;
            for (int i = 0; i < onClick.GetPersistentEventCount(); i++){
                string method = onClick.GetPersistentMethodName(i);
                if (method == "QuitGame" || method == "Quit"){
                    button.gameObject.SetActive(false);
                    break;
                }
            }
        }
    }
}
