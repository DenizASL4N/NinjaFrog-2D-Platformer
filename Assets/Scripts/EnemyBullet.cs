using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 20;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        
        rb.gravityScale = 0;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            
            Vector2 direction = (player.transform.position - transform.position).normalized;

            
            rb.velocity = direction * speed;
        }

        
        Destroy(gameObject, 3f);
    }

    void OnTriggerEnter2D(Collider2D hitInfo)
    {
       
        if (hitInfo.CompareTag("PlayerBullet"))
        {
            Destroy(hitInfo.gameObject); 
            Destroy(gameObject);         
            return; 
        }
        
        if (hitInfo.CompareTag("Enemy")) return;

        
        if (hitInfo.CompareTag("Player"))
        {
            PlayerMovement playerScript = hitInfo.GetComponent<PlayerMovement>();
            if (playerScript != null)
            {
                playerScript.TakeDamage(damage);
            }
            Destroy(gameObject);
        }

        
        if (hitInfo.CompareTag("Ground") || hitInfo.CompareTag("Wall"))
        {
            Destroy(gameObject);
        }
    }
}