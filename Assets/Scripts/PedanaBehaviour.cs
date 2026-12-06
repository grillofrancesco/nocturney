using UnityEngine;

public class PedanaBehaviour : MonoBehaviour
{
    Rigidbody rbPlayer;
    Collider colliderPlayer;
    Light lightGlobe;

    [Header ("Modalità")]
    public bool salto = false;
    public bool slowMotion = false;
    // Salto
    [HideInInspector]
    public bool rotatedState;
    GameObject player;
    [Header ("Salto")]
    public float forzaSalto = 20f;
    public float forzaResistenza = -30f;

    // Slow Motion
    bool slowMotionState = false;
    [Header ("SlowMotion")]
    public float slowDownFactor = 0.5f;
    public int durata = 80;
    float startTimeScale;
    float startFixedDeltaTime;
    // Switch
    bool azionabile = false;

    float posizionePedana;
    Quaternion quatRotazione;

    void Awake(){
        player = GameObject.Find("playerModel_Centered");
        rbPlayer = player.GetComponent<Rigidbody>();
        colliderPlayer = player.GetComponent<Collider>();
        lightGlobe = player.GetComponent<Collisione>().lightGlobe;

        posizionePedana = rbPlayer.position.z;
        startTimeScale = Time.timeScale;
        startFixedDeltaTime = Time.fixedDeltaTime;
    }

    void Update (){
        // Implementare controllo costo Mistic
        if (Input.GetKey(KeyCode.Space) && azionabile) {
            // Reset impostazioni
            GameManager.misticInGame -= 1;
            lightGlobe.shadowStrength -= .20f;

            if (salto == true){
                rbPlayer.AddForce(0, forzaSalto, forzaResistenza, ForceMode.VelocityChange);  // Fa saltare player
                SetRotation();
                rotatedState = true;
            }
            if (slowMotion == true){
                Time.timeScale = slowDownFactor;
                Time.fixedDeltaTime = startFixedDeltaTime * slowDownFactor;
                slowMotionState = true;
            }
            azionabile = false;
        }
        if (rotatedState){
            rbPlayer.rotation = Quaternion.Lerp(rbPlayer.rotation, quatRotazione,4f*Time.deltaTime);
            if (rbPlayer.rotation == quatRotazione || (rbPlayer.position.z - posizionePedana) > 60){
                rotatedState = false;
            }
        }
        if (slowMotionState){
            if ((rbPlayer.position.z - posizionePedana) > durata){
                //Debug.Log("Resetting");
                Time.timeScale = startTimeScale;
                Time.fixedDeltaTime = startFixedDeltaTime;
                slowMotionState = false;
            }
        }

    }

    void OnTriggerEnter (Collider ColInfo){
        // --------------Controlla numero Mistic-----------------
        if (ColInfo.name == "playerModel_Centered")
            Debug.Log("Entrato in");
            posizionePedana = rbPlayer.transform.position.z;
            if (GameManager.misticInGame >= 1){
                azionabile = true;
            }
    }
    void OnTriggerExit (Collider ColInfo){
        Debug.Log("Uscito da ");
        azionabile = false;
    }

    void SetRotation(){
        // Prende rotazione player
        int indice = Random.Range(0,3);
        // Esegue un salto random
        if (indice == 0){
            quatRotazione =  Quaternion.Euler(0,180,0) * rbPlayer.rotation;
        } else if (indice == 1){
            quatRotazione =  Quaternion.Euler(180,0,0) * rbPlayer.rotation;     
        } else if (indice == 2){
            quatRotazione =  Quaternion.Euler(180,-90,0) * rbPlayer.rotation;   
        }  else if (indice == 3){
            quatRotazione =  Quaternion.Euler(0,-180,0) * rbPlayer.rotation;   
        } 
    }
}
