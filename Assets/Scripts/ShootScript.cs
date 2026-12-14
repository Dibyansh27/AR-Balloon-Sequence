using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShootScript : MonoBehaviour
{
    // Start is called before the first frame update
    public Camera arCamera;
    public GameObject popSoundObject;
    public static int  score;
    public Text scoreText;

    public void prac()
    {
        RaycastHit hit;
        if (Physics.Raycast(arCamera.transform.position, arCamera.transform.forward, out hit))
        {
            if (BalloonScript.selectedNumber == 1)
            {
                if (hit.transform.name == "1(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                    Debug.Log(BalloonScript.selectedNumber);
                }
            }
            if (BalloonScript.selectedNumber == 2)
            {
                if (hit.transform.name == "2(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 3)
            {
                if (hit.transform.name == "3(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 4)
            {
                if (hit.transform.name == "4(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 5)
            {
                if (hit.transform.name == "5(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 6)
            {
                if (hit.transform.name == "6(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 7)
            {
                if (hit.transform.name == "7(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 8)
            {
                if (hit.transform.name == "8(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 9)
            {
                if (hit.transform.name == "9(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
            if (BalloonScript.selectedNumber == 10)
            {
                if (hit.transform.name == "10(Clone)")
                {
                    Destroy(hit.transform.gameObject);
                    Instantiate(popSoundObject);
                    score = score + 1;
                    scoreText.text = score + "";
                    BalloonScript.selectedNumber++;
                }
            }
        }
    }
}
