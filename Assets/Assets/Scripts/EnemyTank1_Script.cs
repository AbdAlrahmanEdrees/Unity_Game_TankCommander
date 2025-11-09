using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTank1_Script : MonoBehaviour
{
    public float hitPoints = 30f;
    public bool rightDirection = false;
    public float moveSpeed = 5f;

    public bool rotated = false;
    public Transform missileLaunchPoint1;
    public Transform missileLaunchPoint2;
    public float missileTimer = 0f;
    public float missileSpawnRate = 20f;
    public GameObject enemyMissile;
    public static Vector3 launchDirection;
    // Start is called before the first frame update
    void Start()
    {
        if (gameObject.transform.position.x < 0)
        {
            rightDirection = true;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float randomLx_limit = +Random.Range(-20, -15);
        float randomRx_limit = +Random.Range(15, 20);
        if (rightDirection && transform.position.x < randomLx_limit)
        {
            gameObject.transform.position = transform.position + (Vector3.right * moveSpeed) * Time.deltaTime;
            if (rotated)
            {
                transform.Rotate(0, 180, 0);
                rotated = false;
            }
        }
        else if (transform.position.x > randomRx_limit)
        {
            gameObject.transform.position = transform.position + (Vector3.left * moveSpeed) * Time.deltaTime;
            if (!rotated)
            {
                transform.Rotate(0, 180, 0);
                rotated = true;
            }

        }

        if (hitPoints <= 0)
        {
            Score_Text_Script.updateScore();
            Destroy(gameObject);

        }

        if (missileTimer < missileSpawnRate)
        {
            missileTimer += Time.deltaTime;
        }
        else 
        {
            LaunchMissile();
            missileTimer = 0f;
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
            hitPoints -= 30;

            Debug.Log(hitPoints);
        }

        if (col.gameObject.CompareTag("Ammo"))
        {
            Destroy(col.gameObject);
            hitPoints -= Ammo_Script.ammoDamage;

        }
    }


    void LaunchMissile()
    {
        // Calculate the launch direction
        launchDirection = (missileLaunchPoint2.position - missileLaunchPoint1.position).normalized;
        GameObject missile = Instantiate(enemyMissile, missileLaunchPoint2.position, gameObject.transform.rotation);

        // Instantiate the missile at the launch point
        //GameObject missile = Instantiate(enemyMissile, missileLaunchPoint2.position, Quaternion.LookRotation(launchDirection));

        // Apply force to the missile to launch it
        Rigidbody2D missileRigidbody = missile.GetComponent<Rigidbody2D>();
        missileRigidbody.AddForce(launchDirection * 1500f);
        //missileRigidbody.AddForce(new Vector2(missileRigidbody.velocity.x, 1000f));
    }
}
