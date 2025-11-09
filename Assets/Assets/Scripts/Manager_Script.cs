using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Manager_Script : MonoBehaviour
{
    public static GameObject gameoverUI;
    public bool gameover = false;
    // Start is called before the first frame update
    void Start()
    {
        gameoverUI = GameObject.FindGameObjectWithTag("GameOverUI");
        gameoverUI.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (gameover)
        {
            //gameoverUI.SetActive(true);
        }
    }
    public static void updateScore()
    {
        Score_Text_Script.scoreValue++;
    }
    public static void activateGameOver()
    {
        gameoverUI.SetActive(true);
    }

    public void replay()
    {
        Debug.Log("replay");
        SceneManager.LoadScene("SampleScene");
    }
}
