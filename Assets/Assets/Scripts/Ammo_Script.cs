using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ammo_Script : MonoBehaviour
{
    public float deadTimer = 0f;
    public static float ammoDamage=1f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        deadTimer += Time.deltaTime;
        if (deadTimer > 1f)
        {
            Destroy(gameObject);
        }
    }
}
