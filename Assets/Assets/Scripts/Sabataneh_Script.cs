using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sabataneh_Script : MonoBehaviour
{
    public float rotationSpeed = 100f;
    public SpriteRenderer sp;

    /// missile
    public Transform missileLaunchPoint1;
    public Transform missileLaunchPoint2;
    public float missileTimer = 0f;
    public float missileSpawnRate = 1f;
    public GameObject playerMissile;
    public static Vector3 launchDirection;

    //       ammo
    public Transform ammoLaunchPoint1;
    public Transform ammoLaunchPoint2;
    public float ammoTimer = 0f;
    public float ammoSpawnRate = 50;
    public GameObject playerAmmo;
    public static Vector3 ammolaunchDirection;
    // Start is called before the first frame update
    void Start()
    {
        sp=GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    // Rotation speed factor

    void Update()
    {
        // Check for upward arrow key input
        if (Input.GetKey(KeyCode.Comma))
        {
            // Rotate positively around the Z-axis
            transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
        }

        // Check for downward arrow key input
        if (Input.GetKey(KeyCode.Period))
        {  
            // Rotate negatively around the Z-axis
            transform.Rotate(Vector3.back * rotationSpeed * Time.deltaTime);
        }
        if (missileTimer < missileSpawnRate)
        {
            missileTimer += Time.deltaTime;
        }
        else if (Input.GetButtonDown("Jump"))
        {
                LaunchMissile();
                missileTimer = 0f;
        }


        if (ammoTimer < ammoSpawnRate)
        {
            ammoTimer++;
        }
        else if (Input.GetKey(KeyCode.LeftAlt)|| Input.GetKey(KeyCode.LeftControl))
        {
            LaunchAmmo();
            ammoTimer = 0f;
        }

    }
    void LaunchMissile()
    {
        // Calculate the launch direction
        launchDirection = (missileLaunchPoint2.position - missileLaunchPoint1.position).normalized;
        GameObject missile=Instantiate(playerMissile, new Vector2(missileLaunchPoint2.transform.position.x, missileLaunchPoint2.transform.position.y), gameObject.transform.rotation);

        // Instantiate the missile at the launch point
        //GameObject missile = Instantiate(playerMissile, missileLaunchPoint2.position, Quaternion.LookRotation(launchDirection));

        // Apply force to the missile to launch it
        Rigidbody2D missileRigidbody = missile.GetComponent<Rigidbody2D>();
        missileRigidbody.AddForce(launchDirection * 1500f);
        //missileRigidbody.AddForce(new Vector2(missileRigidbody.velocity.x, 1000f));
    }

    void LaunchAmmo()
    {
        // Calculate the launch direction
        ammolaunchDirection = (ammoLaunchPoint2.position - ammoLaunchPoint1.position).normalized;
        GameObject missile = Instantiate(playerAmmo, new Vector2(ammoLaunchPoint2.transform.position.x, ammoLaunchPoint2.transform.position.y), gameObject.transform.rotation);


        Rigidbody2D missileRigidbody = missile.GetComponent<Rigidbody2D>();
        missileRigidbody.AddForce(ammolaunchDirection * 3500f);
    }
}
