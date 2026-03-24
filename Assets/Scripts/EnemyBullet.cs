using Unity.VisualScripting;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public int Bul = 20;
    void OnCollisionEnter(Collision collision)
    {
        
    }
    void OnCollisionStay(Collision collision)
    {
        
    }
    void OnCollisionExit(Collision collision)
    {
        

        if (collision.gameObject.tag == "Player")
        {
            Move player = collision.gameObject.GetComponent<Move>();
            if (player != null)
            {
                if (player.health <= 0)
                {
                    Debug.Log("game over.");
                    UnityEditor.EditorApplication.isPlaying = false;
                }
                else
                {
                    player.health -= Bul;
                }
            }
        }
        else if (collision.gameObject.tag != "Wall" && collision.gameObject.tag != "Enemy")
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
