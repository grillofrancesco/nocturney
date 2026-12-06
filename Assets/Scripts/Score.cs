using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Score : MonoBehaviour
{
    public Transform player;
    public Text scoreText;
    Shadow shadow;
    int flag = 0;

    void Awake(){
        shadow = scoreText.GetComponent<Shadow>();
    }

    // Update is called once per frame
    void Update()
    {
        float position = player.position.z / 4;

        if (flag == 0){
            if (position < 25){
                scoreText.text = SaveManager.instance.currentDeaths.ToString();
            }else{
                flag += 1;
            }
        }
        if (flag == 1){
            flag+=1;
            shadow.enabled = false;
            StartCoroutine(FadeOutCR());
        }
    }
    
    IEnumerator FadeOutCR(){
        float duration = 0.55f; //0.55 secs
        float currentTime = 0f;
        while(currentTime < duration){
            float alpha = Mathf.Lerp(1f, -0.5f, currentTime/duration);
            scoreText.color = new Color(scoreText.color.r, scoreText.color.g, scoreText.color.b, alpha);
            currentTime += Time.deltaTime;
            yield return null;
        }
        yield break;
    }

}
