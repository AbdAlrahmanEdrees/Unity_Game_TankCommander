using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner_Script : MonoBehaviour
{
    public GameObject helicopter;
    public GameObject tank_1;
    public GameObject tank_2;
    public float helicopterSpawnRate = 8;
    public float tank_1_spawnRate = 10;
    public float tank_2_spawnRate = 15;
    public float helicopterTimer = 0;
    public float tank_1_timer = 0;
    public float tank_2_timer = 0;
    // Start is called before the first frame update
    void Start()
    {
        //GameObject g = Instantiate(go);
       // go=GameObject.FindGameOb
    }

    // Update is called once per frame
    void Update()
    {
        float randomx = +Random.Range(-10, 10);
        float randomy = +Random.Range(3.4f, 7f);
        float randomDirection = +Random.Range(-1, 1);
        Vector2 randomPos = new Vector2(randomx, -4f);

        if (helicopterTimer < helicopterSpawnRate)
        {
            helicopterTimer += Time.deltaTime;
        }
        else
        {
            if(randomDirection>=0)
                Instantiate(helicopter, new Vector2(-24,randomy), transform.rotation);
            else 
                Instantiate(helicopter, new Vector2(23, randomy), transform.rotation);
            helicopterTimer = 0;
        }

        if (tank_1_timer < tank_1_spawnRate)
        {
            tank_1_timer += Time.deltaTime;
        }
        else
        {
            if (randomDirection >= 0)
                Instantiate(tank_1, new Vector2(-24, -7), transform.rotation);
            else
                Instantiate(tank_1, new Vector2(23, -7), transform.rotation);
            tank_1_timer = 0;
        }


        if (tank_2_timer < tank_2_spawnRate)
        {
            tank_2_timer += Time.deltaTime;
        }
        else
        {
            if (randomDirection >= 0)
                Instantiate(tank_2, new Vector2(-24, -7), transform.rotation);
            else
                Instantiate(tank_2, new Vector2(23, -7), transform.rotation);
            tank_2_timer = 0;
        }
    }
}
