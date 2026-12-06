using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimazioniMenu : MonoBehaviour
{
    public enum Oggetto {Pianeti, Tronco, Globo};
    public Oggetto oggetto;
    Light pointLight;
    Transform troncoT;
    Transform pianetiT;
    Vector3 originalPosition;
    Vector3 tempPos = new Vector3();
    Vector3 posOffset = new Vector3();
    public float frequency = 0.3f;
    public float amplitude = 1f;

    // Start is called before the first frame update
    void Start()
    {
        if (oggetto == Oggetto.Globo){
            pointLight = GetComponent<Light>();

        }else if (oggetto == Oggetto.Pianeti){
            pianetiT = GetComponent<Transform>();
        }else if (oggetto == Oggetto.Tronco){
            troncoT = GetComponent<Transform>();
            posOffset = transform.position;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (pianetiT != null)
            RotateSlowly();
        if (troncoT != null){
            // Float up/down with a Sin()
            tempPos = posOffset;
            tempPos.y += Mathf.Sin (Time.fixedTime * Mathf.PI * frequency) * amplitude;
    
            transform.position = tempPos;
        }
    }

    void RotateSlowly(){
        pianetiT.Rotate(new Vector3(0,2,0) * Time.deltaTime);
    }
    
}
