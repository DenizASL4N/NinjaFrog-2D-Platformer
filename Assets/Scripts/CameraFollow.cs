using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;  // Takip edilecek kişi (Player)
    public Vector3 offset = new Vector3(0, 1, -10); // Mesafe ayarı (Y:1 biraz yukarıdan bakar)

    void LateUpdate()
    {
        // Hedef (Player) yoksa hata verme
        if (target == null) return;

        // Kameranın yeni pozisyonu = Karakterin X ve Y'si + Bizim belirlediğimiz fark
        // Z eksenini -10'da tutuyoruz ki her şeyi görebilsin.
        transform.position = new Vector3(target.position.x + offset.x, target.position.y + offset.y, offset.z);
    }
}