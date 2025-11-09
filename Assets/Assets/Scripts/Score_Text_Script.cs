using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class Score_Text_Script : MonoBehaviour
{
    public static int scoreValue = 0;
    public static Text scoreText;
    public static GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
        scoreText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static void updateScore()
    {
        //scoreText.text=
        scoreValue++;
        scoreText.text = "Score: " + scoreValue;
        if (scoreValue == 5)
        {
            GameOverMessage_Script.setMessage("YOU WON");
            Manager_Script.activateGameOver();
            Destroy(player);
        }
    }
}
