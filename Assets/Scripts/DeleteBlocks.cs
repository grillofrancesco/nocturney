using UnityEngine;

public class DeleteBlocks : MonoBehaviour
{
    Transform player;
    float sorpasso;
    public float visione = 200;

    [SerializeField]
    MeshRenderer meshRenderer;
    //bool flag = true;
    void Start(){
        player = GameObject.Find("playerModel_Centered").transform;
        /*
        if (transform.position.z - player.position.z > 200){
            meshRenderer.enabled = false;
            flag = false;       // Per gli ostacoli che all'inizio vengono nascosti
        }*/
    }

    // Update is called once per frame
    void Update()
    {   
        /*
        sorpasso = transform.position.z - player.position.z;
        if (sorpasso <= visione && !flag){              // se sono a meno di quanto visione dice e sono stati nascosti
            meshRenderer.enabled = true;
            flag = true;
        }*/
        sorpasso = player.position.z - transform.position.z;
        if (sorpasso > 10)
        {
            Destroy(gameObject);
            // gameObject.SetActive(false);
        } 
    }
}
