using System;
using Unity.Mathematics;
using UnityEngine;

public class ProjectileShooter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject Projectile;
    public Transform spawnPoint;
    public int rotSpeed = 5;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetMouseButtonDown(0) == true)
        {
            GameObject obj = Instantiate(Projectile, spawnPoint.position, spawnPoint.rotation);
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            rb.useGravity = true;

            if (rb != null)
            {
                rb.linearVelocity = spawnPoint.up * 100.0f;
            }
            Destroy(obj, 10f);
        }
        if(Input.GetMouseButtonDown(1) == true)
        {
            GameObject obj = Instantiate(Projectile, spawnPoint.position, spawnPoint.rotation);
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            rb.useGravity = false;
            if (rb != null)
            {
                rb.linearVelocity = spawnPoint.up * 200.0f;
            }
            Destroy(obj, 10f);
        }
        

        
        float v = Input.GetAxis("Mouse Y");

        transform.Rotate(Vector3.left * v * 10.0f);
    }
}
