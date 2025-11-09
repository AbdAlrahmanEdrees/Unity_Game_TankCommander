using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class GameOverMessage_Script : MonoBehaviour
{
    public static Text messageText;
    // Start is called before the first frame update
    void Start()
    {
        messageText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public static void setMessage(string message)
    {
        messageText.text = message;
    }
}
