using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    
    [Header("SESLER")]
    public AudioClip jumpSound;
    public AudioClip shootSound;
    public AudioClip hurtSound;
    public AudioClip coinSound;
    public AudioClip healSound;
    private AudioSource audioSrc;

    [Header("Hareket Ayarları")]
    public float speed = 6f;
    public float jumpForce = 14f;

    [Header("Zıplama Ayarları")]
    public int maxJumps = 2;
    private int remainingJumps;

    [Header("Saldırı Ayarları")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.5f;
    private float nextFireTime = 0f;

    [Header("Can Sistemi")]
    public float maxHealth = 100f;
    public float currentHealth;
    public Image healthBarImage;
    public float damageCooldown = 1.0f;
    private float lastDamageTime;

    [Header("Puan Sistemi")]
    public int score = 0;
    public Text scoreText;

    
    [Header("Paneller")]
    public GameObject winPanel;      
    public GameObject gameOverPanel; 
    public GameObject pausePanel;   

    
    [Header("FİNAL ÖZEL (Sadece Level 3)")]
    public GameObject finalVictoryPanel; 
    public Text finalScoreText;          

    [Header("Düşme Sınırı")]
    public float fallThreshold = -10f;

    private float horizontalInput;
    private Rigidbody2D rb;
    private Animator anim;
    private bool isDead = false;
    private bool isPaused = false;

    void Start()
    {
        Time.timeScale = 1;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        audioSrc = GetComponent<AudioSource>();

        remainingJumps = maxJumps;
        currentHealth = maxHealth;
        UpdateScoreUI();
    }

    void Update()
    {
        if (isDead) return;

        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        if (isPaused) return;

        CheckFall();

        horizontalInput = Input.GetAxisRaw("Horizontal");
        anim.SetFloat("Speed", Mathf.Abs(horizontalInput));

        if (horizontalInput > 0.01f) transform.localScale = new Vector3(4, 5, 1);
        else if (horizontalInput < -0.01f) transform.localScale = new Vector3(-4, 5, 1);

        
        if (Input.GetButtonDown("Jump") && remainingJumps > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            remainingJumps--;
            if (jumpSound != null) audioSrc.PlayOneShot(jumpSound);
        }

        
        if ((Input.GetButtonDown("Fire1") || Input.GetKeyDown(KeyCode.F)) && Time.time > nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void FixedUpdate()
    {
        if (isDead || isPaused)
        {
            rb.velocity = Vector2.zero;
            return;
        }
        rb.velocity = new Vector2(horizontalInput * speed, rb.velocity.y);
    }

    void Shoot()
    {
        if (bulletPrefab == null || firePoint == null) return;
        GameObject newBullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
        if (transform.localScale.x < 0) newBullet.transform.Rotate(0f, 180f, 0f);
        if (shootSound != null) audioSrc.PlayOneShot(shootSound);
    }

    public void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null) pausePanel.SetActive(true);
        Time.timeScale = 0;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null) pausePanel.SetActive(false);
        Time.timeScale = 1;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground")) remainingJumps = maxJumps;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            TakeDamage(20);
            if (horizontalInput > 0) rb.velocity = new Vector2(-5f, 5f);
            else rb.velocity = new Vector2(5f, 5f);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDead) return;

        if (collision.CompareTag("Trap"))
        {
            if (Time.time - lastDamageTime > damageCooldown)
            {
                TakeDamage(20);
                lastDamageTime = Time.time;
            }
        }
        if (collision.CompareTag("Coin"))
        {
            score += 10;
            UpdateScoreUI();
            if (coinSound != null) audioSrc.PlayOneShot(coinSound);
            Destroy(collision.gameObject);
        }
        if (collision.CompareTag("Heal"))
        {
            Heal(20);
            if (healSound != null) audioSrc.PlayOneShot(healSound);
            Destroy(collision.gameObject);
        }

        
        if (collision.CompareTag("Finish"))
        {
            SaveLevelAndScore();

            
            if (SceneManager.GetActiveScene().name == "Level3")
            {
                ShowFinalVictory();
            }
            
            else
            {
                WinGame();
            }
        }
    }

    void CheckFall()
    {
        if (transform.position.y < fallThreshold) GameOver();
    }

    public void TakeDamage(float damageAmount)
    {
        if (isDead) return;

        currentHealth -= damageAmount;
        UpdateHealthUI();

        if (hurtSound != null) audioSrc.PlayOneShot(hurtSound);

        if (currentHealth <= 0) GameOver();
    }

    public void GameOver()
    {
        if (isDead) return;
        isDead = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        Time.timeScale = 0;
    }

    
    void WinGame()
    {
        isDead = true;
        if (winPanel != null) winPanel.SetActive(true);
        Time.timeScale = 0;
    }

    
    void ShowFinalVictory()
    {
        isDead = true;
        Time.timeScale = 0; 

        if (finalVictoryPanel != null)
        {
            finalVictoryPanel.SetActive(true); 

            
            int totalScore = PlayerPrefs.GetInt("TotalScore", 0);
            if (finalScoreText != null)
                finalScoreText.text = "TEBRİKLER!\nTOPLAM PUAN: " + totalScore;
        }
    }

    void SaveLevelAndScore()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        int nextLevelIndex = currentSceneIndex + 1;
        if (nextLevelIndex > PlayerPrefs.GetInt("levelReached", 1))
            PlayerPrefs.SetInt("levelReached", nextLevelIndex);

        int totalMoney = PlayerPrefs.GetInt("TotalScore", 0);
        PlayerPrefs.SetInt("TotalScore", totalMoney + score);
        PlayerPrefs.Save();
    }

    void UpdateHealthUI() { if (healthBarImage != null) healthBarImage.fillAmount = currentHealth / maxHealth; }
    void UpdateScoreUI() { if (scoreText != null) scoreText.text = "Puan: " + score; }

    void Heal(float healAmount)
    {
        currentHealth += healAmount;
        if (currentHealth > maxHealth) currentHealth = maxHealth;
        UpdateHealthUI();
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
}