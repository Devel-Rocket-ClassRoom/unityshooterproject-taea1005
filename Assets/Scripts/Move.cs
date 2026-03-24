using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using UnityEngine;

public class Move : MonoBehaviour
{
    public int health = 120;
    public float rotSpeed = 0.5f;
    public float jumpSpeed = 20f;
    public float delayTime = 1f;
    private float timer = 0f;
    void Update()
    {
        Vector3 a = new Vector3(-0.3f, 0, 0);
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(a);
            
        }

        Vector3 d = new Vector3(0.3f, 0, 0);
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(d);
            
        }

        Vector3 w = new Vector3(0, 0, 0.3f);
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(w);
           
        }

        Vector3 s = new Vector3(0, 0, -0.3f);
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(s);
            
        }
        timer += Time.deltaTime; // 프레임마다 시간을 더함
        if (timer >= delayTime)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Rigidbody rb = GetComponent<Rigidbody>();
                if (rb)
                {
                    rb.AddForce(Vector3.up * jumpSpeed, ForceMode.Impulse);
                }
                timer = 0.0f;
            }
        }


        float h = Input.GetAxis("Mouse X");
        
        transform.Rotate(transform.up, h * rotSpeed);
    }
}