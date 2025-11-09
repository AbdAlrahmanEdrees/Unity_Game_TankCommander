using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank_Player_Script : MonoBehaviour
{
    public int hitPoints = 100;
    public bool rotated = false;
    public float gamespeed =5f;
    public SpriteRenderer sp;
    // Start is called before the first frame update


    void Start()
    {
        sp = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        float hInput = Input.GetAxis("Horizontal");




        if (Input.GetKey(KeyCode.A) && transform.position.x > -17)
        {
            transform.Translate(new Vector2(-hInput, 0) * gamespeed * Time.deltaTime);
            //sp.flipX = true;
            //if (sabatanehRotation.flipX == true)
            //{
            //    // Reset rotation
            //    sabatanehRotation.transform.rotation = Quaternion.identity;


            //    sabatanehRotation.flipX = false;
            //}
            //Debug.Log("\n\nRotation ");
            if (!rotated)
            {
                transform.Rotate(0, 180, 0);
                rotated = true;
            }
        }
        else if (Input.GetKey(KeyCode.D) && transform.position.x < 17)
        {
            transform.Translate(new Vector2(hInput, 0) * gamespeed * Time.deltaTime);
            //sp.flipX = false;
            //if (sabatanehRotation.flipX == false)
            //{
            //    // Reset rotation
            //    sabatanehRotation.transform.rotation = Quaternion.identity;


            //    sabatanehRotation.flipX = true;
            //}
            if (rotated)
            {
                transform.Rotate(0, 180, 0);
                rotated = false;
            }
        }
    }
    private void LateUpdate()
    {

        if (hitPoints <= 0)
        {
            Destroy(gameObject);
            GameOverMessage_Script.setMessage("You Lost!");
            Manager_Script.activateGameOver();
        }
    }

    //private void FixedUpdate()
    //{


    //}


    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.gameObject.CompareTag("Small Explosion"))
        {
            hitPoints -= 10;
            Hit_Points_Text_Script.updateHitPoints(hitPoints);

        }

        if (col.gameObject.CompareTag("Big Explosion"))
        {
            hitPoints -= 20;
            Hit_Points_Text_Script.updateHitPoints(hitPoints);

        }
    }


}

