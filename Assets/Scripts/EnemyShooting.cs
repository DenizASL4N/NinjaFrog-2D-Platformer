using UnityEngine;

public class EnemyShooting : MonoBehaviour
{
    public GameObject bulletPrefab; 
    public float range = 10f;       
    public float shootInterval = 2f; 

    private float shootTimer;
    private Transform player;

    void Start()
    {
        
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        
        float distance = Vector2.Distance(transform.position, player.position);

        
        if (distance < range)
        {
            shootTimer += Time.deltaTime;

            if (shootTimer >= shootInterval)
            {
                Shoot();
                shootTimer = 0; 
            }
        }
    }

    void Shoot()
    {
        Vector3 spawnPos = transform.position + new Vector3(0, 0.5f, 0);
        
        Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
    }

    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, range);
    }
}