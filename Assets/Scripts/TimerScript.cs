using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TimerScript : MonoBehaviour
{
    float timeLeft=60f;
    public GameObject gameOverScreen;
    public Text finalScoreText;
    public Text timeLeftText;
    public Text scoreText;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft=timeLeft-Time.deltaTime;
        timeLeftText.text= timeLeft + "";

        if(timeLeft<0){
            GameOver();
        }
        if(BalloonScript.selectedNumber == 11)
        {
            gamecomplete();
        }
    }
    void GameOver(){
         gameOverScreen.SetActive(true);
         finalScoreText.text="Score: " + ShootScript.score;
    }
    void gamecomplete()
    {
        timeLeft = 60f;
        ShootScript.score = 0;
        scoreText.text = 0 + "";
        BalloonScript.selectedNumber = 1;
    }
    public void RestartGame(){
        gameOverScreen.SetActive(false);
       timeLeft=60f;
      ShootScript.score=0;
     scoreText.text= 0 + "";
        BalloonScript.selectedNumber = 1;
    }
}
