using UnityEngine;

public class CheckCollision : MonoBehaviour   
{   public int Bul = 20;
    void OnCollisionEnter(Collision collision)
    {
        
    }
    void OnCollisionStay(Collision collision)
    {
        
    }
    void OnCollisionExit(Collision collision)
    {
        
        
        if(collision.gameObject.tag == "Enemy")
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy != null)
            {
                if(enemy.health <= 0)
                {
                    Destroy(collision.gameObject);
                }
                else
                {
                    enemy.health -= Bul;
                }
            }
        }
        else if(collision.gameObject.tag != "Player" && collision.gameObject.tag != "Wall" && collision.gameObject.tag != "Enemy")
        {
            Destroy(collision.gameObject);
        }
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
