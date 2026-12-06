using UnityEngine;

public class CameraController : MonoBehaviour{

    public Transform player;
    public Vector3 playerVelocity;
    public Vector3 offset;
    public GameObject speedLines;

    void Start(){
        player = GameObject.Find("playerModel_Centered").transform;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.position + offset;

        CheckSpeedLines();
    }

    void CheckSpeedLines(){
        // se si supera una certa soglia vengono mostrate le speedLines
        // da cambiare con la velocità

        playerVelocity = player.GetComponent<Rigidbody>().linearVelocity;
        if (playerVelocity.z > 60){
            speedLines.SetActive(true);
        }else{
            speedLines.SetActive(false);
        }
    }
}
