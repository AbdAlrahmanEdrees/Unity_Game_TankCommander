using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Missile_Script : MonoBehaviour
{
    public GameObject bigExplosion;
    public float moveSpeed = 5f;
    public float deadZone = 25;
    public float hitPoints = 10;
    // Start is called before the first frame update
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        gameObject.transform.position = transform.position + (-Vector3.up * moveSpeed) * Time.deltaTime;

        if (hitPoints <= 0)
        {
            Destroy(gameObject);

        }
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
        if (!col.gameObject.CompareTag("Enemy"))
        {
            Instantiate(bigExplosion, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y), bigExplosion.transform.rotation);

            Destroy(gameObject);
            Debug.Log("\n\nbig missile col enter\n\n");
        }
    }
    void OnTriggerEnter2D(Collider2D col)
    {
        if (!col.gameObject.CompareTag("Enemy")&& !col.gameObject.CompareTag("Ammo"))
        {
            Instantiate(bigExplosion, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y), bigExplosion.transform.rotation);

            Destroy(gameObject);
        }

        else if(col.gameObject.CompareTag("Ammo"))
        {
            Instantiate(bigExplosion, new Vector2(gameObject.transform.position.x, gameObject.transform.position.y), bigExplosion.transform.rotation);

            Destroy(col.gameObject);
            hitPoints -= Ammo_Script.ammoDamage;

        } 
    }

}
