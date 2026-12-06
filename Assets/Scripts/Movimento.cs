using UnityEngine;
using UnityEngine.SceneManagement;

public class Movimento : MonoBehaviour
{
    public Rigidbody rb;
    GameManager GameManager;
    string sceneNumber;
    public float propulsione = 2000f;
    public float forzalaterale = 500f;
    void Awake(){
        sceneNumber = SceneManager.GetActiveScene().name;
        GameManager = FindObjectOfType<GameManager>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        // Forza Propulsiva
        rb.AddForce(0, 0, propulsione * Time.deltaTime);
        // Input Movimento
        if (Input.GetKey("d"))
        {
            rb.AddForce(forzalaterale * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (Input.GetKey("a"))
        {
            rb.AddForce(-forzalaterale * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (Input.GetKey(KeyCode.RightArrow)) {
            rb.AddForce(forzalaterale * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            rb.AddForce(-forzalaterale * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (rb.position.y < -1f)
        {
            propulsione = -200f;
            GameManager.EndGame();
        }
        if (sceneNumber != "n9" && sceneNumber != "n10" && sceneNumber != "Imp2" && sceneNumber != "n8"){
            // Forza Gravità (Indipendentemente dal fatto che stia toccando terra o meno)
            if (rb.position.y > 4f){
                rb.AddForce(0,-20 * Time.deltaTime,0, ForceMode.VelocityChange);
            }
        }
    }
}
