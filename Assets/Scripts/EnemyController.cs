using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Efekt ve Ses")]
    public GameObject deathEffect;
    public AudioClip deathSound;

    [Header("UI Ayarları (YENİ)")]
    public GameObject damagePopupPrefab; 

    [Header("Can Ayarları")]
    public int maxHealth = 100; 
    int currentHealth;

    [Header("Hareket Ayarları")]
    public float speed = 2f;
    public Transform pointA;
    public Transform pointB;
    private Transform currentTarget;

    public bool facingRight = true;

    
    private Animator anim;

    void Start()
    {
        currentHealth = maxHealth;
        currentTarget = pointB;
        anim = GetComponent<Animator>(); 
    }

    void Update()
    {
        
        Vector2 targetPosition = new Vector2(currentTarget.position.x, transform.position.y);
        transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

        
        if (currentTarget.position.x > transform.position.x && !facingRight) Flip();
        else if (currentTarget.position.x < transform.position.x && facingRight) Flip();

        
        if (Mathf.Abs(transform.position.x - currentTarget.position.x) < 0.1f)
        {
            if (currentTarget == pointA) currentTarget = pointB;
            else currentTarget = pointA;
        }
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        
        if (damagePopupPrefab != null)
        {
            
            GameObject popup = Instantiate(damagePopupPrefab, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);

            
            popup.GetComponent<DamagePopup>().Setup(damage);
        }
        

        
        if (anim != null) anim.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        
        if (deathEffect != null)
        {
            Instantiate(deathEffect, transform.position, Quaternion.identity);
        }

        
        if (deathSound != null)
        {
            GameObject soundObj = new GameObject("TempDeathSound");
            soundObj.transform.position = transform.position;

            AudioSource audio = soundObj.AddComponent<AudioSource>();
            audio.clip = deathSound;
            audio.volume = 1f;
            audio.spatialBlend = 0f;

            audio.Play();
            Destroy(soundObj, deathSound.length);
        }
        else
        {
            Debug.Log("DİKKAT: Düşmanın 'Death Sound' kutusu BOŞ!");
        }

        Destroy(gameObject);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            
        }
    }
}