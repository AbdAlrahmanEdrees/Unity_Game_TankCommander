using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMissile_Script : MonoBehaviour
{

    public float deadZone = 25;
    // Start is called before the first frame update
    public GameObject smallExplosion;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
    }
    private void LateUpdate()
    {
        if (gameObject.transform.position.x > deadZone || gameObject.transform.position.x < -deadZone)
        {
            Destroy(gameObject);
        }
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player"))
        {
            Instantiate(smallExplosion, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y + 1), smallExplosion.transform.rotation);

            Destroy(gameObject);
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.gameObject.CompareTag("Player"))
        {
            Instantiate(smallExplosion, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y + 1), smallExplosion.transform.rotation);
            
            Destroy(gameObject);
        }
    }
}
