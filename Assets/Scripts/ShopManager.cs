using System.Collections;
using UnityEngine.UI;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    public GameObject spiegaMistic;
    bool showMistic = false;
    [Header("DialogBox per acquisti")]
    public Transform shopBox;                   // Ottieni & X
    public Transform negativeBox;               // Impossibile acquistare per mancata successione
    public Transform notPaidBox;                // Fondi non sufficienti

    [Header("Lista Acquistabili")]
    public Button[] buttons;
    int[] prezzi = {0,6,10,3};
    int purchased;
    int equippedModel;      // Queste 3 vengono salvate e sovrascritte grazie ai salvataggi
    int misticRaccolti;
    int selectedModel;      // Modello di cui è visualizzato ora il dialogBox (questa no)
    public Color coloreTesto;

    void Start()
    {
        purchased = SaveManager.instance.purchased;
        equippedModel = SaveManager.instance.equippedModel;
        misticRaccolti = SaveManager.instance.misticNumber;
        shopBox.localPosition = new Vector2(0,-OffScreen());
        negativeBox.localPosition = new Vector2(0,-OffScreen());
    }

    // Distanza (in unità del Canvas) per nascondere i dialog fuori schermo.
    // Screen.height è in pixel: con Canvas Scaler e finestre piccole (es. nel browser) non bastava.
    float OffScreen(){
        Canvas canvas = shopBox.GetComponentInParent<Canvas>();
        float altezzaCanvas = canvas != null ? ((RectTransform)canvas.rootCanvas.transform).rect.height : Screen.height;
        return altezzaCanvas * 1.5f;
    }

    public void UpdateCounterMistic(){
        Text misticCounter = GameObject.Find("MisticCounter").GetComponent<Text>();
        misticCounter.text = "x "+misticRaccolti.ToString();
    }
    public void showHideSpiegaMistic(){
        if (!showMistic){
            showMistic = true;
            spiegaMistic.GetComponent<Text>().color = coloreTesto;
            spiegaMistic.SetActive(showMistic);
            StartCoroutine(NascondiOptions(3));
        }
    }
    IEnumerator NascondiOptions(float seconds){
        yield return new WaitForSeconds(seconds);

        float duration = 0.55f; //0.55 secs
        float currentTime = 0f;
        while(currentTime < duration){
            float alpha = Mathf.Lerp(1f, -0.5f, currentTime/duration);
            spiegaMistic.GetComponent<Text>().color = new Color(spiegaMistic.GetComponent<Text>().color.r, spiegaMistic.GetComponent<Text>().color.g, spiegaMistic.GetComponent<Text>().color.b, alpha);
            currentTime += Time.deltaTime;
            yield return null;
        }
        showMistic = false;
        spiegaMistic.SetActive(showMistic);
        yield break;
    }

    void equipaggiaModello(int model){
        equippedModel = model;

        // SALVA
        SaveManager.instance.misticNumber = misticRaccolti;
        SaveManager.instance.purchased = purchased;
        SaveManager.instance.equippedModel = equippedModel;
        SaveManager.instance.Save();
    }

    public void buttonClick(int model){
        // Dato che dà problemi passare due parametri, bisogna sapere che model > 3 devono essere acquistati con mistic

        selectedModel = model;          // Fa sapere alle altre funzioni quale modello sta venendo selezionato
        if(model <= purchased){
            // seleziona modello
            equipaggiaModello(model);
            
            CloseDialog(shopBox);
            CloseDialog(negativeBox);
            
            Debug.Log("Modello selezionato"+model);
            
            // Spawn effects
            

            return;
        }
        if (model == purchased + 1){
            // Mostra scheda per comprare
            CloseDialog(negativeBox);
            showBox(shopBox);

        }else{
            // Mostra scheda che dice impossibile comprare
            CloseDialog(shopBox);
            showBox(negativeBox);
            StopCoroutine("Wait3Seconds");
            StartCoroutine("Wait3Seconds");
            Debug.Log(model);
        }
    }

    IEnumerator Wait3Seconds(){
        yield return new WaitForSeconds(3);
        CloseDialog(negativeBox);
    }

    public void acquistaModel(){
        // selectedModel è quindi il modello visualizzato al momento

        if (selectedModel > 1){         // se deve essere acquistato con mistic
            // Controlla se ha abbastanza mistic per acquistare
            if (prezzi[selectedModel] <= misticRaccolti){
                // Può acquistare
                misticRaccolti -= prezzi[selectedModel];
                purchased += 1;

                equipaggiaModello(selectedModel);

                Debug.Log("Acquistato modello con mistic");

            }else{
                // Mostra box di rifiuto
                showBox(notPaidBox);
            }
        }else{
            int livelloSbloccato = SaveManager.instance.level;           // prende livello sbloccato dal salvataggio
            if (prezzi[selectedModel] <= livelloSbloccato){
                // Può acquistare
                purchased += 1;
                
                equipaggiaModello(selectedModel);

                Debug.Log("Acquistato modello senza mistic");

            }else{
                // Mostra box di rifiuto
                showBox(notPaidBox);
            }
        }
        CloseDialog(shopBox);           // Chiude finestra di shop

        UpdateCounterMistic();

    }
    void showBox(Transform box){
        // Mostra dialog box
        if (box == notPaidBox){         // Viene dall'alto
            box.LeanMoveLocalY(0,0.8f).setEaseOutExpo().delay = 0.2f;
        }else
            box.LeanMoveLocalY(0,0.8f).setEaseOutExpo().delay = 0.08f;
    }
    public void CloseDialog(Transform box){
        if (box == notPaidBox){     // Torna in alto
            box.LeanMoveLocalY(OffScreen(),1.2f).setEaseInCubic().delay = 0.12f;
        }else
            box.LeanMoveLocalY(-OffScreen(),.8f).setEaseInCubic(); 
    }
}
