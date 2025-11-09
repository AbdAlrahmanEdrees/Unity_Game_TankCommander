using System.Collections;
using System.Collections.Generic;
using UnityEngine;
//using UnityEngine.UI;

public class Helicopter_Script : MonoBehaviour
{
    public float hitPoints=20f;
    public float deadZone = 25;
    public float moveSpeed = 5f;
    public float enemyRayDistance;
    public GameObject playerRayObject;
    bool  oneMissle=false;
    public GameObject bigMissile;
    public bool rightDirection=false;
    SpriteRenderer sp;
    //public Text scoreText;
    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.transform.position.x < 0)
        {
            rightDirection = true;
        }
        sp = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if(rightDirection)
        gameObject.transform.position = transform.position + (Vector3.right * moveSpeed) * Time.deltaTime;
        else
        {
            gameObject.transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
            sp.flipX = true;
        }

        RaycastHit2D hitPlayerTank = Physics2D.Raycast(playerRayObject.transform.position, -Vector2.up);
        //Debug.DrawRay(playerRayObject.transform.position, -Vector2.up * hitPlayerTank.distance, Color.red);
        //   Debug.Log("hitground.distance" + hitground.distance + " Hit: "+ hitground.collider.name);
        //RaycastHit2D hitEnemy = Physics2D.Raycast(PlayerRayObject.transform.position, Vector2.right * new Vector2(moveInput, 0), enemyRayDistance);

        if (hitPlayerTank.collider!=null && hitPlayerTank.collider.gameObject.CompareTag("Player")&&!oneMissle)
        {
            Instantiate(bigMissile,new Vector2(gameObject.transform.position.x,gameObject.transform.position.y),bigMissile.transform.rotation);
            oneMissle = true;
            //Destroy(playerRayObject);
        }



        if (hitPoints <= 0)
        {
            Score_Text_Script.updateScore();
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

    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Small Explosion"))
        {
            hitPoints -= 10;
            Debug.Log(hitPoints);
        }

        if (col.gameObject.CompareTag("Big Explosion"))
        {
            hitPoints -= 10;
            Debug.Log(hitPoints);

        }

        if (col.gameObject.CompareTag("Ammo"))
        {
            Destroy(col.gameObject);
            hitPoints -= Ammo_Script.ammoDamage;
            Debug.Log("ammo damage: " + hitPoints);
        }
    }


}
