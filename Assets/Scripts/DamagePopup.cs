using UnityEngine;
using UnityEngine.UI;
using TMPro; // Eğer TextMeshPro kullanırsan bu gerekebilir ama biz normal Text kullanıyoruz

public class DamagePopup : MonoBehaviour
{
    
    public Text damageText;

    
    public float moveSpeed = 2f;

    
    public float destroyTime = 1f;

    
    public void Setup(int damageAmount)
    {
        
        damageText.text = "-" + damageAmount.ToString();
    }

    void Start()
    {
        
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);
    }
}