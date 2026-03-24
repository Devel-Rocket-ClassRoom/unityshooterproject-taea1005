using System.Numerics;
using System.Threading.Tasks;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int health = 100;
    public GameObject EnemyBullet;
    public Transform spawnPoint;
    public float delayTime = 1f;
    private float timer = 0f;
    public Transform patrolPoint1;
    public Transform patrolPoint2;
    public float patrolSpeed = 2.0f;

    private Transform targetPoint;
    void Start()
    {
        Vector3 pos = patrolPoint1.position;
        pos.y = transform.position.y;
        patrolPoint1.position = pos;

        pos = patrolPoint2.position;
        pos.y = transform.position.y;
        patrolPoint2.position = pos;

        targetPoint = patrolPoint1;
    }

    // Update is called once per frame
    void Update()
    {
        
        timer += Time.deltaTime; // 프레임마다 시간을 더함
        if (timer >= delayTime)
        {            
            GameObject obj = Instantiate(EnemyBullet, spawnPoint.position, spawnPoint.rotation);
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            rb.useGravity = true;
            if (rb != null)
            {
                rb.linearVelocity = spawnPoint.forward * 50.0f;
            }
            timer = 0.0f;
            Destroy(obj, 10f);
        }
        Patrol();
               
    }
    void Patrol()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position,patrolSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPoint.position) < 0.05f)
        {
            if (targetPoint == patrolPoint1)
                targetPoint = patrolPoint2;
            else if(targetPoint == patrolPoint2)
                targetPoint = patrolPoint1;
        }

    }
    
        
}
