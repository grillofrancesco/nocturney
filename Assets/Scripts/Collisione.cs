using System.Collections;
using UnityEngine;

public class Collisione : MonoBehaviour
{
    public Movimento move;
    public Rigidbody rb;
    public Light lightGlobe;

    void Awake(){
        lightGlobe.shadowStrength = GameManager.misticInGame * .2f;
    }

    void OnCollisionEnter (Collision ColInfo)
    {
        if (ColInfo.collider.tag == "Ostacoli") 
        {
            move.enabled = false;
            rb.useGravity = false;
            rb.AddForce(0, 200 * Time.deltaTime, 0, ForceMode.VelocityChange);  // Muove verso l'alto
            Time.timeScale = 1f;
            Time.fixedDeltaTime = .01f;
            // Riduce luce lightGlobe fino a 0
            StartCoroutine( FadeOut() );
            FindObjectOfType<GameManager>().EndGame();
        }
    }
    IEnumerator FadeOut(){
        yield return 1.5f;
        while (lightGlobe.intensity > 0){
            lightGlobe.intensity -= Time.deltaTime;       // Sfuma fino a spegnere
            //lightGlobe.color = Color.Lerp(lightGlobe.color, Color.red, Time.deltaTime);     // Colora di rosso
            yield return 0.01f;
        }
    }
}
