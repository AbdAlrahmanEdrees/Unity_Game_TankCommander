using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Hit_Points_Text_Script : MonoBehaviour
{
    public static Text hitPointsText;
    // Start is called before the first frame update
    void Start()
    {
        hitPointsText = GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {

    }

    public static void updateHitPoints(int hp)
    {
        //scoreText.text=
        if (hp < 0) hp = 0;
        hitPointsText.text = "Hit Points: " + hp;
    }
}
