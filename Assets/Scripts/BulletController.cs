using UnityEngine;

public class BulletController : MonoBehaviour
{
    public float speed = 10f;
    public float lifeTime = 2f;
    public int damage; 

    void Start()
    {
        
        int level = PlayerPrefs.GetInt("DamageLevel", 1);

        
        if (level == 1)
        {
            damage = 34; 
        }
        else if (level == 2)
        {
            damage = 50; 
        }
        else if (level >= 3)
        {
            damage = 100; 
        }

        
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("EnemyBullet"))
        {
            Destroy(collision.gameObject); 
            Destroy(gameObject);           
            return; 
        }
        

        
        if (collision.CompareTag("Player")) return;

        
        if (collision.CompareTag("Enemy"))
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();
            if (enemy != null)
            {
                
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }

        
        if (collision.CompareTag("Ground") || collision.CompareTag("Wall") || collision.CompareTag("Trap"))
        {
            Destroy(gameObject);
        }
    }
}