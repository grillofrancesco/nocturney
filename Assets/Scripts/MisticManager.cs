using UnityEngine;

public class MisticManager : MonoBehaviour
{
    GameObject player;
    Light lightGlobe;
    public ParticleSystem pickUpEffect;

    void Awake()
    {
        GameManager.misticInGame = GameManager.misticRaccolti;
        
        player = GameObject.Find("playerModel_Centered");
        lightGlobe = player.GetComponent<Collisione>().lightGlobe;
        lightGlobe.shadowStrength = GameManager.misticRaccolti * 0.20f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(15,30,-15) * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other){
        // Se colpisce player
        if (other.name == "playerModel_Centered"){
            PickUp();
        }
    }

    void PickUp(){
        // Spawn cool effect
        Instantiate(pickUpEffect,transform.position,Quaternion.identity);

        // Aumenta forza luce
        lightGlobe.shadowStrength += .20f;

        // Aumenta contatore interno
        GameManager.misticInGame += 1;
        Debug.Log(GameManager.misticInGame);
        // Destroy gameObject
        Destroy(gameObject);

    }
}