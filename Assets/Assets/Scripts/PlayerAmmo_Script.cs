using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAmmo_Script : MonoBehaviour
{
    public float moveSpeed = 5f;
    public GameObject point1;
    public GameObject point2;
    float a, b, x;
    // Start is called before the first frame update
    void Start()
    {
        //point1.transform.position = transform.TransformPoint(point1.transform.position);
        //point2.transform.position = transform.TransformPoint(point2.transform.position);
        Vector2 worldPoint1 = transform.TransformPoint(point1.transform.position);
        Vector2 worldPoint2 = transform.TransformPoint(point2.transform.position);
        a = (worldPoint2.y - worldPoint1.y) / (worldPoint2.x - worldPoint1.x);
        b = worldPoint1.y - a *worldPoint1.x;
        x = worldPoint2.x;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 newpos = new Vector2(a * x + b, x);
        gameObject.transform.position = newpos;
        x += 0.01f;
    }
    void OnCollisionEnter2D(Collision2D col)
    {
        if (!col.gameObject.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
